namespace NileWings.ViewModels
{
    public class RewardsVM
    {
        public string TierName { get; set; } = "Blue";
        public int PointsBalance { get; set; }
        public int LifetimePoints { get; set; }
        public int ExpiringIn30Days { get; set; }
        public int FlightsThisYear { get; set; }
        public string? NextTierName { get; set; }
        public int PointsToNextTier { get; set; }
        public decimal EarnMultiplier { get; set; } = 1m;
        public byte FreeBaggageKg { get; set; }
        public decimal ProgressPercent { get; set; }
        public string PerksEn { get; set; } = string.Empty;
        public string PerksAr { get; set; } = string.Empty;
        public List<LedgerRowVM> Ledger { get; set; } = new();
    }

    public class LedgerRowVM
    {
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Points { get; set; }
        public int BalanceAfter { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
