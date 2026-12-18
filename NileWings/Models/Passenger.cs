namespace NileWings.Models
{
    public class Passenger
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public PassengerType PassengerType { get; set; }
        public DocumentType DocumentType { get; set; }
        public string DocumentNumber { get; set; } = null!;
        public string Nationality { get; set; } = "EG";

        public Booking Booking { get; set; } = null!;
        public Ticket? Ticket { get; set; }
    }
}
