namespace NileWings.ViewModels
{
    public class MyTripsVM
    {
        /// <summary>Trips for the signed-in customer. Empty until the model layer supplies bookings.</summary>
        public List<TripRowVM> Upcoming { get; set; } = new();
        public List<TripRowVM> Past { get; set; } = new();
        public bool IsSignedIn { get; set; }
    }

    public class TripRowVM
    {
        public string Pnr { get; set; } = null!;
        public string FlightNumber { get; set; } = null!;
        public string Route { get; set; } = null!;
        public string Departure { get; set; } = null!;
        public string Seats { get; set; } = null!;
        public TripStatus Status { get; set; }
        public bool CanCancel { get; set; }
        public bool CanCheckIn { get; set; }
    }
}
