using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class ProfileVM
    {
        [Required(ErrorMessage = "Enter your full name.")]
        public string Name { get; set; } = null!;

        [Display(Name = "Mobile number")]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        [Display(Name = "National ID / Passport")]
        public string? NationalId { get; set; }

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        public string Email { get; set; } = null!;
        public string TierName { get; set; } = "Blue";
        public int PointsBalance { get; set; }
        public int LifetimePoints { get; set; }
    }
}
