namespace NileWings.ViewModels
{
    public class PopularRoutesVM
    {
        /// <summary>Published routes. Empty until the model layer supplies routes.</summary>
        public List<PopularRouteRowVM> Routes { get; set; } = new();
    }

    public class PopularRouteRowVM
    {
        public string Origin { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public string Duration { get; set; } = null!;
        public decimal FromPrice { get; set; }
    }
}
