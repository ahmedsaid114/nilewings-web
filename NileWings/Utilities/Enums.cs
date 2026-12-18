namespace NileWings.Utilities
{
    public enum CabinClass
    {
        Economy = 1,
        Business = 2
    }

    public enum PassengerType
    {
        Adult = 1,
        Child = 2,
        Infant = 3
    }

    public enum FlightStatus
    {
        Scheduled = 1,
        Delayed = 2,
        Boarding = 3,
        Departed = 4,
        Cancelled = 5
    }

    public enum PaymentMethod
    {
        Card = 1,
        Wallet = 2,
        Points = 3
    }

    public enum TripStatus
    {
        Upcoming = 1,
        Completed = 2,
        Cancelled = 3
    }
}
