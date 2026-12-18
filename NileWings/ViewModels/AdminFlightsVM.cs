using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class AdminFlightsVM
    {
        public string? Search { get; set; }
        public FlightStatus? Status { get; set; }

        /// <summary>Scheduled flights. Empty until the model layer supplies flights.</summary>
        public List<AdminFlightRowVM> Flights { get; set; } = new();

        public FlightStatusFormVM Form { get; set; } = new();
    }

    public class AdminFlightRowVM
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string Route { get; set; } = null!;
        public string Departs { get; set; } = null!;
        public string AircraftModel { get; set; } = null!;
        public FlightStatus Status { get; set; }
        public int SeatsSold { get; set; }
        public int TotalSeats { get; set; }
        public string? Gate { get; set; }
    }

    public class FlightStatusFormVM
    {
        [Required]
        public int FlightId { get; set; }

        public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

        [StringLength(10)]
        public string? Gate { get; set; }
    }
}
