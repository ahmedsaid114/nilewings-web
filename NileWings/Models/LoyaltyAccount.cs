namespace NileWings.Models
{
    public class LoyaltyAccount
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int TierId { get; set; }
        public int PointsBalance { get; set; }
        public int LifetimePoints { get; set; }
        public DateTime MemberSince { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;
        public LoyaltyTier Tier { get; set; } = null!;
        public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
    }
}
