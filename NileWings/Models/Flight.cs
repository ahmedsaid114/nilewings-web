namespace NileWings.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = null!;
        public int RouteId { get; set; }
        public int AircraftId { get; set; }
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public string? Gate { get; set; }
        public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

        public Route Route { get; set; } = null!;
        public Aircraft Aircraft { get; set; } = null!;
        public ICollection<FlightSeat> Seats { get; set; } = new List<FlightSeat>();
    }
}
