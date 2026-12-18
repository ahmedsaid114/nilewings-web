namespace NileWings.ViewModels
{
    public class AdminBookingsVM
    {
        public string? Search { get; set; }
        public List<AdminBookingRowVM> Bookings { get; set; } = new();
    }

    public class AdminBookingRowVM
    {
        public string Pnr { get; set; } = null!;
        public string CustomerName { get; set; } = null!;
        public string CustomerEmail { get; set; } = null!;
        public string Route { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string Cabin { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int Passengers { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
