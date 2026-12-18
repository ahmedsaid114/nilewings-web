namespace NileWings.ViewModels
{
    public class FlightSearchVM
    {
        public SearchVM Criteria { get; set; } = new();

        /// <summary>Flights matching the criteria. Empty until the model layer supplies flights.</summary>
        public List<FlightRowVM> Flights { get; set; } = new();

        /// <summary>Five day price strip around the chosen date.</summary>
        public List<FareDayVM> FareStrip { get; set; } = new();
    }

    public class FlightRowVM
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string AircraftModel { get; set; } = null!;
        public string Departure { get; set; } = null!;
        public string Arrival { get; set; } = null!;
        public string Duration { get; set; } = null!;
        public decimal Fare { get; set; }
        public int SeatsAvailable { get; set; }
        public int TotalSeats { get; set; }
    }

    public class FareDayVM
    {
        public string Day { get; set; } = null!;
        public decimal Price { get; set; }
        public bool Selected { get; set; }
    }
}
