using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    /// <summary>The search form on the home page and the results header.</summary>
    public class SearchVM
    {
        public string? From { get; set; }
        public string? To { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        public CabinClass Cabin { get; set; } = CabinClass.Economy;

        [Range(1, 9, ErrorMessage = "Between 1 and 9 passengers.")]
        public int Passengers { get; set; } = 1;
    }
}
