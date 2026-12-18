using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NileWings.ViewModels
{
    public class CheckoutVM
    {
        public int FlightId { get; set; }
        public CabinClass Cabin { get; set; }
        public List<long> SeatIds { get; set; } = new();
        [ValidateNever]
        public List<string> SeatLabels { get; set; } = new();

        [ValidateNever]
        public string FlightNumber { get; set; } = null!;
        [ValidateNever]
        public string OriginCode { get; set; } = null!;
        [ValidateNever]
        public string DestinationCode { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }

        public List<PassengerInputVM> Passengers { get; set; } = new();

        [Required(ErrorMessage = "Enter a contact email.")]
        [EmailAddress]
        [Display(Name = "Contact email")]
        public string ContactEmail { get; set; } = null!;

        [Required(ErrorMessage = "Enter a contact mobile number.")]
        [Phone]
        [Display(Name = "Mobile for SMS PNR")]
        public string ContactPhone { get; set; } = null!;

        [Display(Name = "Redeem loyalty points")]
        public int PointsToUse { get; set; }

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;

        public decimal FareTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal PointsDiscount { get; set; }
        public decimal Total { get; set; }
        public int PointsEarned { get; set; }
        public int PointsBalance { get; set; }
        public int MaxRedeemablePoints { get; set; }
        public List<FareLine> Lines { get; set; } = new();
    }

    public class PassengerInputVM
    {
        [Required(ErrorMessage = "Enter the passenger's first name.")]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Enter the passenger's last name.")]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Enter the national ID or passport number.")]
        [Display(Name = "National ID / Passport")]
        public string DocumentNumber { get; set; } = null!;

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; } = new DateOnly(1990, 1, 1);
    }
}
