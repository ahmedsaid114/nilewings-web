namespace NileWings.ViewModels
{
    public class DashboardVM
    {
        public List<KpiVM> Kpis { get; set; } = new();

        /// <summary>Route level booking stats for the last 7 days. Empty until the model layer exists.</summary>
        public List<RouteStatVM> Routes { get; set; } = new();

        /// <summary>Next departures today. Empty until the model layer exists.</summary>
        public List<DepartureRowVM> NextDepartures { get; set; } = new();

        // Dynamic fare simulator input.
        public string? SimulatorRoute { get; set; }
        public int OccupancyPercent { get; set; } = 55;
        public CabinClass Cabin { get; set; } = CabinClass.Economy;
        public decimal? BaseFare { get; set; }
        public decimal? SimulatedFare { get; set; }
    }

    public class KpiVM
    {
        public string Label { get; set; } = null!;
        public string Value { get; set; } = "0";
        public string? Unit { get; set; }
        public string? Note { get; set; }
    }

    public class RouteStatVM
    {
        public string Route { get; set; } = null!;
        public int Passengers { get; set; }
        public decimal LoadPercent { get; set; }
        public decimal AverageFare { get; set; }
    }

    public class DepartureRowVM
    {
        public string FlightNumber { get; set; } = null!;
        public string Route { get; set; } = null!;
        public string Departs { get; set; } = null!;
        public decimal LoadPercent { get; set; }
        public string? Gate { get; set; }
    }
}
