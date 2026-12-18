namespace NileWings.ViewModels
{
    public class FlightSearchVM
    {
        public SearchVM Search { get; set; } = new();
        public string OriginCode { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public string OriginCity { get; set; } = null!;
        public string DestinationCity { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public bool PricingReady { get; set; } = true;
        public List<FlightRowVM> Flights { get; set; } = new();
        public List<PriceDayVM> FareStrip { get; set; } = new();
    }

    public class FlightRowVM
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public int DurationMin { get; set; }
        public string AircraftModel { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int SeatsAvailable { get; set; }
        public int TotalSeats { get; set; }
        public decimal EconomyPrice { get; set; }
        public decimal BusinessPrice { get; set; }
        public int EconomyPoints { get; set; }
        public int BusinessPoints { get; set; }
    }

    public class PriceDayVM
    {
        public DateOnly Date { get; set; }
        public decimal FromPrice { get; set; }
        public int FlightCount { get; set; }
        public bool Selected { get; set; }
    }
}
