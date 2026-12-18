namespace NileWings.ViewModels
{
    public class RewardsVM
    {
        public int PointsBalance { get; set; }
        public string? TierName { get; set; }
        public string? NextTierName { get; set; }
        public int PointsToNextTier { get; set; }
        public decimal ProgressPercent { get; set; }
        public decimal PointValue { get; set; } = LoyaltyRules.EgpPerPoint;
        public int MinRedeemPoints { get; set; } = LoyaltyRules.MinRedeemPoints;

        /// <summary>Point movements. Empty until the model layer supplies the loyalty ledger.</summary>
        public List<PointRowVM> Ledger { get; set; } = new();
    }

    public class PointRowVM
    {
        public string Date { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Points { get; set; }
    }
}
