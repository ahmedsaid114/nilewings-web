namespace NileWings.ViewModels
{
    public class AdminBookingsVM
    {
        public string? Search { get; set; }

        /// <summary>Bookings in the system. Empty until the model layer supplies bookings.</summary>
        public List<AdminBookingRowVM> Bookings { get; set; } = new();
    }

    public class AdminBookingRowVM
    {
        public string Pnr { get; set; } = null!;
        public string Customer { get; set; } = null!;
        public string Route { get; set; } = null!;
        public string FlightNumber { get; set; } = null!;
        public int Passengers { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = null!;
        public string CreatedAt { get; set; } = null!;
    }
}
