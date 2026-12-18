namespace NileWings.ViewModels
{
    public class HomeVM
    {
        public SearchVM Search { get; set; } = new();

        /// <summary>One row per airport in the network. Empty until the model layer supplies airports.</summary>
        public List<NetworkRowVM> Network { get; set; } = new();
    }

    public class NetworkRowVM
    {
        public string Code { get; set; } = null!;
        public string AirportName { get; set; } = null!;
        public int DailyDepartures { get; set; }
        public decimal FromPrice { get; set; }
    }
}
