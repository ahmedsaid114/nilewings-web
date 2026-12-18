using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class AdminAirportsVM
    {
        /// <summary>Airports in the network. Empty until the model layer supplies airports.</summary>
        public List<AdminAirportRowVM> Airports { get; set; } = new();

        public AirportFormVM Form { get; set; } = new();
    }

    public class AdminAirportRowVM
    {
        public int AirportId { get; set; }
        public string Code { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Routes { get; set; }
    }

    public class AirportFormVM
    {
        [Required(ErrorMessage = "Code is required.")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Use the three letter IATA code.")]
        public string? Code { get; set; }

        [Required(ErrorMessage = "City is required.")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Airport name is required.")]
        public string? Name { get; set; }
    }
}
