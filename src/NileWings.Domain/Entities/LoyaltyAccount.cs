using NileWings.Domain.Common;

namespace NileWings.Domain.Entities;

public class LoyaltyAccount : IHasRowVersion
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public int TierId { get; set; }
    public int PointsBalance { get; set; }
    public int LifetimePoints { get; set; }
    public DateTime MemberSince { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = [];

    public ApplicationUser User { get; set; } = default!;
    public LoyaltyTier Tier { get; set; } = default!;
    public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
}
