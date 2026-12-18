namespace NileWings.ViewModels
{
    public class AdminFlightsVM
    {
        public DateOnly Date { get; set; }
        public List<AdminFlightRowVM> Flights { get; set; } = new();
    }

    public class AdminFlightRowVM
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string OriginCode { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public string AircraftModel { get; set; } = null!;
        public string? Gate { get; set; }
        public FlightStatus Status { get; set; }
        public int SeatsSold { get; set; }
        public int TotalSeats { get; set; }
        public int OccupancyPercent { get; set; }
        public decimal Revenue { get; set; }
    }
}
