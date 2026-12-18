using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class CheckoutVM
    {
        public int FlightId { get; set; }
        public string? FlightNumber { get; set; }
        public string? Route { get; set; }
        public string? Departure { get; set; }
        public List<string> SeatLabels { get; set; } = new();

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string? ContactEmail { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(20)]
        public string? ContactPhone { get; set; }

        public List<PassengerInputVM> Passengers { get; set; } = new();

        /// <summary>Fare breakdown. Empty until the model layer supplies pricing rules.</summary>
        public List<FareLineVM> FareLines { get; set; } = new();

        public decimal Total { get; set; }

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;
    }

    public class PassengerInputVM
    {
        [Required(ErrorMessage = "First name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string? LastName { get; set; }

        [StringLength(20)]
        public string? DocumentNumber { get; set; }

        public string? SeatNumber { get; set; }
    }

    public class FareLineVM
    {
        public string Label { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
