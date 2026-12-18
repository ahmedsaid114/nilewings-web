namespace NileWings.Domain.Entities;

public class Route
{
    public int Id { get; set; }
    public int OriginAirportId { get; set; }
    public int DestinationAirportId { get; set; }
    /// <summary>Haversine great-circle distance, computed once when the route is created.</summary>
    public decimal DistanceKm { get; set; }
    public int EstimatedDurationMin { get; set; }
    public bool IsActive { get; set; } = true;

    public Airport Origin { get; set; } = default!;
    public Airport Destination { get; set; } = default!;
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
