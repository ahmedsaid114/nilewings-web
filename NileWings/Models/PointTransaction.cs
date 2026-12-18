namespace NileWings.Models
{
    /// <summary>
    /// Append-only ledger. Balances are never edited directly: every movement is a row here,
    /// which is what makes the number on the rewards page auditable.
    /// </summary>
    public class PointTransaction
    {
        public long Id { get; set; }
        public int LoyaltyAccountId { get; set; }
        public int? BookingId { get; set; }
        public PointTxnType Type { get; set; }
        public int Points { get; set; }
        public int BalanceAfter { get; set; }
        public int RemainingPoints { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Note { get; set; }

        public LoyaltyAccount LoyaltyAccount { get; set; } = null!;
        public Booking? Booking { get; set; }
    }
}
