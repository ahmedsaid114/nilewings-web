namespace NileWings.ViewModels
{
    public class BoardingPassVM
    {
        public string Pnr { get; set; } = null!;
        public string PassengerName { get; set; } = null!;
        public string TicketNumber { get; set; } = null!;
        public string FlightNumber { get; set; } = null!;
        public string OriginCode { get; set; } = null!;
        public string OriginCity { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public string DestinationCity { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public int DurationMin { get; set; }
        public string AircraftModel { get; set; } = null!;
        public string? Gate { get; set; }
        public string SeatNumber { get; set; } = null!;
        public string Cabin { get; set; } = null!;
        public string TierName { get; set; } = "Blue";
        public string QrPayload { get; set; } = null!;
    }
}
