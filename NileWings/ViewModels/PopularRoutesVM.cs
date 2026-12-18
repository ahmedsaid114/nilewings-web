namespace NileWings.ViewModels
{
    public class PopularRoutesVM
    {
        public List<PopularRouteRowVM> Routes { get; set; } = new();
    }

    public class PopularRouteRowVM
    {
        public string OriginCode { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public string OriginCity { get; set; } = null!;
        public string DestinationCity { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public int DurationMin { get; set; }
        public decimal FromPrice { get; set; }
    }
}
