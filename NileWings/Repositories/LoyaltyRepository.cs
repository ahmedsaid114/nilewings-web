using NileWings.Utilities;

namespace NileWings.Repositories
{
    public class LoyaltyRepository : Repository<LoyaltyAccount>, ILoyaltyRepository
    {
        public LoyaltyRepository(INileWingsStore store) : base(store)
        {
        }

        public async Task<LoyaltyAccount?> GetWithTierAsync(Guid userId)
        {
            return await Task.FromResult(_store.LoyaltyAccounts.FirstOrDefault(a => a.UserId == userId));
        }

        /// <summary>
        /// Returns null when the loyalty tiers are not configured yet: the account cannot exist
        /// without a tier, and inventing one here would be data the application does not own.
        /// </summary>
        public async Task<LoyaltyAccount?> EnsureAccountAsync(Guid userId)
        {
            var existing = await GetWithTierAsync(userId);
            if (existing is not null) return existing;

            var blue = _store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).FirstOrDefault();
            if (blue is null) return null;

            var account = new LoyaltyAccount
            {
                UserId = userId,
                TierId = blue.Id,
                Tier = blue,
                MemberSince = DateTime.UtcNow
            };
            return await _store.AddAsync(account);
        }

        public async Task<int> EarnAsync(Guid userId, int? bookingId, decimal distanceKm, CabinClass cabin, int passengerCount, string note)
        {
            if (passengerCount <= 0) return 0;
            var account = await EnsureAccountAsync(userId);
            if (account is null) return 0;

            var points = LoyaltyRules.CalcEarn(distanceKm, cabin, account.Tier.EarnMultiplier) * passengerCount;
            if (points <= 0) return 0;

            account.PointsBalance += points;
            account.LifetimePoints += points;

            await _store.AddAsync(new PointTransaction
            {
                LoyaltyAccountId = account.Id,
                BookingId = bookingId,
                Type = PointTxnType.Earn,
                Points = points,
                BalanceAfter = account.PointsBalance,
                RemainingPoints = points,
                ExpiresAt = DateTime.UtcNow.AddMonths(LoyaltyRules.PointsValidityMonths),
                CreatedAt = DateTime.UtcNow,
                Note = note
            });

            ApplyTierUpgrade(account);
            await _store.CommitAsync();
            return points;
        }

        public async Task RedeemAsync(Guid userId, int bookingId, int points)
        {
            if (points <= 0) return;
            var account = await EnsureAccountAsync(userId);
            if (account is null) throw new DomainException("Loyalty points are not available yet.");
            if (points > account.PointsBalance)
                throw new DomainException("You do not have that many points.", 409);

            // FIFO: the oldest earnings are spent first, so expiry always eats the leftovers.
            var earns = _store.PointTransactions
                .Where(t => t.LoyaltyAccountId == account.Id && t.Type == PointTxnType.Earn && t.RemainingPoints > 0)
                .OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
                .ToList();

            var remaining = points;
            foreach (var earn in earns)
            {
                if (remaining == 0) break;
                var take = Math.Min(earn.RemainingPoints, remaining);
                earn.RemainingPoints -= take;
                remaining -= take;
            }

            account.PointsBalance -= points;
            await _store.AddAsync(new PointTransaction
            {
                LoyaltyAccountId = account.Id,
                BookingId = bookingId,
                Type = PointTxnType.Redeem,
                Points = -points,
                BalanceAfter = account.PointsBalance,
                CreatedAt = DateTime.UtcNow,
                Note = "Points redeemed at checkout"
            });
            await _store.CommitAsync();
        }

        /// <summary>Gives back redeemed points and reverses points earned on a cancelled booking.</summary>
        public async Task ReverseBookingAsync(Guid userId, int bookingId)
        {
            var account = await EnsureAccountAsync(userId);
            if (account is null) return;

            var redeemed = _store.PointTransactions
                .Where(t => t.LoyaltyAccountId == account.Id && t.BookingId == bookingId && t.Type == PointTxnType.Redeem)
                .Sum(t => -t.Points);

            if (redeemed > 0)
            {
                account.PointsBalance += redeemed;
                await _store.AddAsync(new PointTransaction
                {
                    LoyaltyAccountId = account.Id,
                    BookingId = bookingId,
                    Type = PointTxnType.Refund,
                    Points = redeemed,
                    BalanceAfter = account.PointsBalance,
                    CreatedAt = DateTime.UtcNow,
                    Note = "Points returned on cancellation"
                });
            }

            var earned = _store.PointTransactions
                .Where(t => t.LoyaltyAccountId == account.Id && t.BookingId == bookingId && t.Type == PointTxnType.Earn)
                .Sum(t => t.Points);

            if (earned > 0)
            {
                var reversal = Math.Min(earned, account.PointsBalance);
                account.PointsBalance -= reversal;
                account.LifetimePoints = Math.Max(0, account.LifetimePoints - earned);
                await _store.AddAsync(new PointTransaction
                {
                    LoyaltyAccountId = account.Id,
                    BookingId = bookingId,
                    Type = PointTxnType.Adjust,
                    Points = -reversal,
                    BalanceAfter = account.PointsBalance,
                    CreatedAt = DateTime.UtcNow,
                    Note = "Points earned on this booking were reversed"
                });
            }

            ApplyTierUpgrade(account);
            await _store.CommitAsync();
        }

        public async Task<(IEnumerable<PointTransaction> Items, int Total)> GetTransactionsAsync(Guid userId, int page, int pageSize)
        {
            var account = await GetWithTierAsync(userId);
            if (account is null) return (Enumerable.Empty<PointTransaction>(), 0);

            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 5, 100);

            var rows = _store.PointTransactions
                .Where(t => t.LoyaltyAccountId == account.Id)
                .OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id)
                .ToList();

            return await Task.FromResult((rows.Skip((page - 1) * pageSize).Take(pageSize), rows.Count));
        }

        private void ApplyTierUpgrade(LoyaltyAccount account)
        {
            var tiers = _store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).ToList();
            if (tiers.Count == 0) return;

            var earned = LoyaltyRules.ResolveTier(tiers, account.LifetimePoints);
            if (earned.Id == account.TierId) return;

            account.TierId = earned.Id;
            account.Tier = earned;
        }
    }
}
