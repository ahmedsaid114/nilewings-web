namespace NileWings.ViewModels
{
    public class AdminRoutesVM
    {
        public List<Route> Routes { get; set; } = new();
        public List<Airport> Airports { get; set; } = new();
        public RouteFormVM Form { get; set; } = new();
    }

    public class RouteFormVM
    {
        public int Id { get; set; }
        public int OriginAirportId { get; set; }
        public int DestinationAirportId { get; set; }
        public int EstimatedDurationMin { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class AirportFormVM
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;
        public string CityAr { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
