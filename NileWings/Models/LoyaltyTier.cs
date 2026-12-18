namespace NileWings.Models
{
    public class LoyaltyTier
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int MinLifetimePoints { get; set; }
        public decimal EarnMultiplier { get; set; }
        public byte FreeBaggageKg { get; set; }
        public string PerksAr { get; set; } = string.Empty;
        public string PerksEn { get; set; } = string.Empty;
    }
}
