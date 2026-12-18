namespace NileWings.ViewModels
{
    public class BoardingPassVM
    {
        public string Pnr { get; set; } = string.Empty;
        public string? PassengerName { get; set; }
        public string? TicketNumber { get; set; }
        public string? FlightNumber { get; set; }
        public string? Route { get; set; }
        public string? Departure { get; set; }
        public string? Arrival { get; set; }
        public string? Gate { get; set; }
        public string? SeatNumber { get; set; }
        public string? Cabin { get; set; }
        public string? BoardingTime { get; set; }

        /// <summary>True once the model layer can supply the booking behind the PNR.</summary>
        public bool HasBooking { get; set; }
    }
}
