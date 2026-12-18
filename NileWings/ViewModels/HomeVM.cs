namespace NileWings.ViewModels
{
    public class HomeVM
    {
        public SearchVM Search { get; set; } = new();
        public List<Airport> Airports { get; set; } = new();
        public List<NetworkRowVM> Network { get; set; } = new();
    }

    public class NetworkRowVM
    {
        public string Code { get; set; } = null!;
        public string AirportName { get; set; } = null!;
        public string City { get; set; } = null!;
        public int DailyDepartures { get; set; }
        public decimal FromPrice { get; set; }
    }
}
