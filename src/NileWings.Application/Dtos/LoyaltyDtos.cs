namespace NileWings.Application.Dtos;

public sealed record LoyaltySummaryDto(
    string TierName, int PointsBalance, int LifetimePoints, int ExpiringIn30Days, int FlightsThisYear,
    string? NextTierName, int PointsToNextTier, decimal EarnMultiplier, byte FreeBaggageKg,
    decimal ProgressPercent, string PerksAr, string PerksEn);

public sealed record PointTransactionDto(
    DateTime CreatedAt, string Description, string Type, int Points, int BalanceAfter, DateTime? ExpiresAt);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
