using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Enter your full name.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Choose a user name.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress, DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Phone]
        [Display(Name = "Mobile number")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Enter a password.")]
        [MinLength(8, ErrorMessage = "The password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "The two passwords do not match.")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
