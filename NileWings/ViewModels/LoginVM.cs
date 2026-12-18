using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Enter your email or user name.")]
        [Display(Name = "Email or user name")]
        public string UserNameOrEmail { get; set; } = null!;

        [Required(ErrorMessage = "Enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
