namespace NileWings.ViewModels
{
    public class MyTripsVM
    {
        public List<TripRowVM> Upcoming { get; set; } = new();
        public List<TripRowVM> Past { get; set; } = new();
    }

    public class TripRowVM
    {
        public string Pnr { get; set; } = null!;
        public string OriginCode { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public string OriginCity { get; set; } = null!;
        public string DestinationCity { get; set; } = null!;
        public string FlightNumber { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public string Status { get; set; } = null!;
        public string Seat { get; set; } = null!;
        public string Cabin { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
        public bool CanCheckIn { get; set; }
        public bool CanCancel { get; set; }
        public bool CanPay { get; set; }
    }
}
