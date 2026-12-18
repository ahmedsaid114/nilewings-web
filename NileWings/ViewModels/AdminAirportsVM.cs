namespace NileWings.ViewModels
{
    public class AdminAirportsVM
    {
        public List<Airport> Airports { get; set; } = new();
        public AirportFormVM Form { get; set; } = new();
    }
}
