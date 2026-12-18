namespace NileWings.Models
{
    /// <summary>One PNR: a set of passengers on one flight, with money and points attached.</summary>
    public class Booking
    {
        public int Id { get; set; }
        public string Pnr { get; set; } = null!;
        public Guid UserId { get; set; }
        public int FlightId { get; set; }
        public CabinClass CabinClass { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string Currency { get; set; } = "EGP";
        public decimal FareTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal PointsDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsUsed { get; set; }
        public int PointsEarned { get; set; }
        public string ContactEmail { get; set; } = null!;
        public string ContactPhone { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public ApplicationUser? User { get; set; }
        public Flight? Flight { get; set; }
        public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
