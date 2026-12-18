namespace NileWings.ViewModels
{
    /// <summary>One entry of an airport picker. Empty until the model layer supplies airports.</summary>
    public class AirportOptionVM
    {
        public string Code { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Name { get; set; } = null!;
    }
}
