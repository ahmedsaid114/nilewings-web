namespace NileWings.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGP";
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? ProviderRef { get; set; }
        /// <summary>Client-supplied key so a double click cannot charge twice.</summary>
        public string IdempotencyKey { get; set; } = null!;
        public decimal RefundedAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }

        public Booking Booking { get; set; } = null!;
    }
}
