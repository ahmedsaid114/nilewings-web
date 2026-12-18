namespace NileWings.ViewModels
{
    public class DashboardVM
    {
        public List<KpiVM> Kpis { get; set; } = new();
        public List<RouteStatVM> Routes { get; set; } = new();
        public List<NextDepartureVM> NextDepartures { get; set; } = new();

        public int RouteId { get; set; }
        public decimal OccupancyPercent { get; set; } = 55m;
        public CabinClass Cabin { get; set; } = CabinClass.Economy;
        public decimal BaseFare { get; set; }
        public decimal SimulatedFare { get; set; }
        public bool PricingReady { get; set; } = true;
    }

    public class KpiVM
    {
        public string Label { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string? Unit { get; set; }
        public string? Note { get; set; }
        public string? ValueClass { get; set; }
        public string? NoteClass { get; set; }
    }

    public class RouteStatVM
    {
        public string Route { get; set; } = null!;
        public int Passengers { get; set; }
        public decimal LoadPercent { get; set; }
        public decimal AverageFare { get; set; }
    }

    public class NextDepartureVM
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string Route { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public int OccupancyPercent { get; set; }
        public string Status { get; set; } = null!;
        public string? Gate { get; set; }
    }
}
