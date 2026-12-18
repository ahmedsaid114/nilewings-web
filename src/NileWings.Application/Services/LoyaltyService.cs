using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Entities;
using NileWings.Domain.Enums;
using NileWings.Domain.Rules;

namespace NileWings.Application.Services;

public interface ILoyaltyService
{
    Task<LoyaltyAccount> EnsureAccountAsync(Guid userId, CancellationToken ct = default);
    Task<LoyaltyAccount> GetAccountAsync(Guid userId, CancellationToken ct = default);
    Task<int> EarnAsync(Guid userId, int? bookingId, decimal distanceKm, CabinClass cabin, int passengerCount, string note, CancellationToken ct = default);
    Task RedeemAsync(Guid userId, int bookingId, int points, CancellationToken ct = default);
    Task ReverseBookingAsync(Guid userId, int bookingId, CancellationToken ct = default);
    Task<int> ExpirePointsAsync(CancellationToken ct = default);
    Task<LoyaltySummaryDto> GetSummaryAsync(Guid userId, CancellationToken ct = default);
    Task<PagedResult<PointTransactionDto>> GetTransactionsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default);
}

public sealed class LoyaltyService(INileWingsStore store, IClock clock) : ILoyaltyService
{
    public async Task<LoyaltyAccount> EnsureAccountAsync(Guid userId, CancellationToken ct = default)
    {
        var account = await store.LoyaltyAccounts.FirstOrDefaultAsync(a => a.UserId == userId, ct);
        if (account is not null) return account;

        var blue = await store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).FirstAsync(ct);
        account = new LoyaltyAccount { UserId = userId, TierId = blue.Id, MemberSince = clock.UtcNow };
        store.Add(account);
        await store.SaveChangesAsync(ct);
        account.Tier = blue;
        return account;
    }

    public async Task<LoyaltyAccount> GetAccountAsync(Guid userId, CancellationToken ct = default)
    {
        var account = await store.LoyaltyAccounts.FirstOrDefaultAsync(a => a.UserId == userId, ct);
        return account ?? await EnsureAccountAsync(userId, ct);
    }

    public async Task<int> EarnAsync(Guid userId, int? bookingId, decimal distanceKm, CabinClass cabin, int passengerCount, string note, CancellationToken ct = default)
    {
        if (passengerCount <= 0) return 0;
        var account = await GetAccountAsync(userId, ct);
        var points = LoyaltyRules.CalcEarn(distanceKm, cabin, account.Tier.EarnMultiplier) * passengerCount;
        if (points <= 0) return 0;

        account.PointsBalance += points;
        account.LifetimePoints += points;

        store.Add(new PointTransaction
        {
            LoyaltyAccountId = account.Id,
            BookingId = bookingId,
            Type = PointTxnType.Earn,
            Points = points,
            BalanceAfter = account.PointsBalance,
            RemainingPoints = points,
            ExpiresAt = clock.UtcNow.AddMonths(LoyaltyRules.PointsValidityMonths),
            CreatedAt = clock.UtcNow,
            Note = note
        });

        await ApplyTierUpgradeAsync(account, ct);
        await store.SaveChangesAsync(ct);
        return points;
    }

    public async Task RedeemAsync(Guid userId, int bookingId, int points, CancellationToken ct = default)
    {
        if (points <= 0) return;
        var account = await GetAccountAsync(userId, ct);
        if (points > account.PointsBalance)
            throw DomainException.Conflict("You do not have that many points.");

        // FIFO: the oldest earnings are spent first, so expiry always eats the leftovers.
        var earns = await store.PointTransactions
            .Where(t => t.LoyaltyAccountId == account.Id && t.Type == PointTxnType.Earn && t.RemainingPoints > 0)
            .OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
            .ToListAsync(ct);

        var remaining = points;
        foreach (var earn in earns)
        {
            if (remaining == 0) break;
            var take = Math.Min(earn.RemainingPoints, remaining);
            earn.RemainingPoints -= take;
            remaining -= take;
        }

        account.PointsBalance -= points;
        store.Add(new PointTransaction
        {
            LoyaltyAccountId = account.Id,
            BookingId = bookingId,
            Type = PointTxnType.Redeem,
            Points = -points,
            BalanceAfter = account.PointsBalance,
            CreatedAt = clock.UtcNow,
            Note = "Points redeemed at checkout"
        });
        await store.SaveChangesAsync(ct);
    }

    /// <summary>Gives back redeemed points and reverses points earned on a cancelled booking.</summary>
    public async Task ReverseBookingAsync(Guid userId, int bookingId, CancellationToken ct = default)
    {
        var account = await GetAccountAsync(userId, ct);

        var redeemed = await store.PointTransactions
            .Where(t => t.LoyaltyAccountId == account.Id && t.BookingId == bookingId && t.Type == PointTxnType.Redeem)
            .SumAsync(t => -t.Points, ct);

        if (redeemed > 0)
        {
            account.PointsBalance += redeemed;
            store.Add(new PointTransaction
            {
                LoyaltyAccountId = account.Id, BookingId = bookingId, Type = PointTxnType.Refund,
                Points = redeemed, BalanceAfter = account.PointsBalance, CreatedAt = clock.UtcNow,
                Note = "Points returned on cancellation"
            });
        }

        var earned = await store.PointTransactions
            .Where(t => t.LoyaltyAccountId == account.Id && t.BookingId == bookingId && t.Type == PointTxnType.Earn)
            .SumAsync(t => t.Points, ct);

        if (earned > 0)
        {
            var reversal = Math.Min(earned, account.PointsBalance);
            account.PointsBalance -= reversal;
            account.LifetimePoints = Math.Max(0, account.LifetimePoints - earned);
            store.Add(new PointTransaction
            {
                LoyaltyAccountId = account.Id, BookingId = bookingId, Type = PointTxnType.Adjust,
                Points = -reversal, BalanceAfter = account.PointsBalance, CreatedAt = clock.UtcNow,
                Note = "Points earned on this booking were reversed"
            });
        }

        await ApplyTierUpgradeAsync(account, ct);
        await store.SaveChangesAsync(ct);
    }

    /// <summary>Daily job: burn down the oldest expired earnings first.</summary>
    public async Task<int> ExpirePointsAsync(CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var expired = await store.PointTransactions
            .Where(t => t.Type == PointTxnType.Earn && t.RemainingPoints > 0 && t.ExpiresAt != null && t.ExpiresAt <= now)
            .ToListAsync(ct);

        var total = 0;
        foreach (var group in expired.GroupBy(t => t.LoyaltyAccountId))
        {
            var account = await store.LoyaltyAccounts.FirstOrDefaultAsync(a => a.Id == group.Key, ct);
            if (account is null) continue;

            var lost = group.Sum(t => t.RemainingPoints);
            if (lost <= 0) continue;
            foreach (var txn in group) txn.RemainingPoints = 0;

            var applied = Math.Min(lost, account.PointsBalance);
            account.PointsBalance -= applied;
            total += applied;

            store.Add(new PointTransaction
            {
                LoyaltyAccountId = account.Id, Type = PointTxnType.Expire, Points = -applied,
                BalanceAfter = account.PointsBalance, CreatedAt = now, Note = "Points expired after 24 months"
            });
        }

        await store.SaveChangesAsync(ct);
        return total;
    }

    public async Task<LoyaltySummaryDto> GetSummaryAsync(Guid userId, CancellationToken ct = default)
    {
        var account = await GetAccountAsync(userId, ct);
        var now = clock.UtcNow;

        var expiring = await store.PointTransactions
            .Where(t => t.LoyaltyAccountId == account.Id && t.Type == PointTxnType.Earn
                        && t.RemainingPoints > 0 && t.ExpiresAt != null && t.ExpiresAt <= now.AddDays(30))
            .SumAsync(t => t.RemainingPoints, ct);

        var yearStart = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var flightsThisYear = await store.Bookings
            .CountAsync(b => b.UserId == userId && b.CreatedAt >= yearStart
                             && b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired, ct);

        var tiers = await store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).ToListAsync(ct);
        var next = tiers.FirstOrDefault(t => t.MinLifetimePoints > account.LifetimePoints);
        var currentIndex = tiers.FindIndex(t => t.Id == account.TierId);
        var floorPoints = currentIndex >= 0 ? tiers[currentIndex].MinLifetimePoints : 0;
        var ceiling = next?.MinLifetimePoints ?? Math.Max(account.LifetimePoints, 1);
        var span = Math.Max(ceiling - floorPoints, 1);
        var progress = Math.Clamp((account.LifetimePoints - floorPoints) * 100m / span, 0m, 100m);

        return new LoyaltySummaryDto(
            account.Tier.Name, account.PointsBalance, account.LifetimePoints, expiring, flightsThisYear,
            next?.Name, next is null ? 0 : next.MinLifetimePoints - account.LifetimePoints,
            account.Tier.EarnMultiplier, account.Tier.FreeBaggageKg, Math.Round(progress, 1),
            account.Tier.PerksAr, account.Tier.PerksEn);
    }

    public async Task<PagedResult<PointTransactionDto>> GetTransactionsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var account = await GetAccountAsync(userId, ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = store.PointTransactions.Where(t => t.LoyaltyAccountId == account.Id);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new PointTransactionDto(t.CreatedAt, t.Note ?? t.Type.ToString(), t.Type.ToString(), t.Points, t.BalanceAfter, t.ExpiresAt))
            .ToListAsync(ct);

        return new PagedResult<PointTransactionDto>(items, page, pageSize, total);
    }

    private async Task ApplyTierUpgradeAsync(LoyaltyAccount account, CancellationToken ct)
    {
        var tiers = await store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).ToListAsync(ct);
        var earned = LoyaltyRules.ResolveTier(tiers, account.LifetimePoints);
        if (earned.Id == account.TierId) return;

        var previous = tiers.FirstOrDefault(t => t.Id == account.TierId)?.Name ?? "Blue";
        account.TierId = earned.Id;
        account.Tier = earned;

        store.Add(new Notification
        {
            UserId = account.UserId,
            Title = $"You are now {earned.Name}",
            Body = $"Welcome to {earned.Name}. Earn rate is now x{earned.EarnMultiplier:0.00} and you get {earned.FreeBaggageKg} kg of checked baggage.",
            CreatedAt = clock.UtcNow
        });
        _ = previous;
    }
}
