using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class AdminRoutesVM
    {
        /// <summary>Published routes. Empty until the model layer supplies routes.</summary>
        public List<AdminRouteRowVM> Routes { get; set; } = new();

        public List<AirportOptionVM> Airports { get; set; } = new();

        public RouteFormVM Form { get; set; } = new();
    }

    public class AdminRouteRowVM
    {
        public int RouteId { get; set; }
        public string Origin { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public int FlightsPerWeek { get; set; }
        public bool IsActive { get; set; }
    }

    public class RouteFormVM
    {
        [Required(ErrorMessage = "Origin is required.")]
        public string? OriginCode { get; set; }

        [Required(ErrorMessage = "Destination is required.")]
        public string? DestinationCode { get; set; }

        [Range(1, 100, ErrorMessage = "Between 1 and 100 flights a week.")]
        public int FlightsPerWeek { get; set; } = 7;

        public bool IsActive { get; set; } = true;
    }
}
