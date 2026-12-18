namespace NileWings.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int FlightId { get; set; }
        public int PassengerId { get; set; }
        /// <summary>Null for infants, who travel on a lap and get no seat.</summary>
        public long? FlightSeatId { get; set; }
        public string TicketNumber { get; set; } = null!;
        public CabinClass CabinClass { get; set; }
        public decimal FareAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Issued;
        public DateTime? CheckedInAt { get; set; }
        public byte BaggageAllowanceKg { get; set; } = 20;

        public Booking Booking { get; set; } = null!;
        public Flight Flight { get; set; } = null!;
        public Passenger Passenger { get; set; } = null!;
        public FlightSeat? FlightSeat { get; set; }
    }
}
