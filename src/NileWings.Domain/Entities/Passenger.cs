using NileWings.Domain.Enums;

namespace NileWings.Domain.Entities;

public class Passenger
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public PassengerType PassengerType { get; set; }
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = default!;
    public string Nationality { get; set; } = "EG";

    public Booking Booking { get; set; } = default!;
    public Ticket? Ticket { get; set; }
}
