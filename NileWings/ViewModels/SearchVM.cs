using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class SearchVM
    {
        [Required]
        [Display(Name = "From (origin)")]
        public string From { get; set; } = "CAI";

        [Required]
        [Display(Name = "To (destination)")]
        public string To { get; set; } = "ASW";

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Departure")]
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        public CabinClass Cabin { get; set; } = CabinClass.Economy;

        [Range(1, 9, ErrorMessage = "A search can hold between 1 and 9 passengers.")]
        public int Passengers { get; set; } = 1;
    }
}
