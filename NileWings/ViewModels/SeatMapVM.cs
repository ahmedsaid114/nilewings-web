namespace NileWings.ViewModels
{
    public class SeatMapVM
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string OriginCode { get; set; } = null!;
        public string DestinationCode { get; set; } = null!;
        public string AircraftModel { get; set; } = null!;
        public DateTime DepartureUtc { get; set; }
        public CabinClass Cabin { get; set; }
        public int Passengers { get; set; } = 1;
        public int BusinessRows { get; set; }
        public int EconomyRows { get; set; }
        public DateTime? HeldUntilUtc { get; set; }
        public long? SelectedSeatId { get; set; }
        public List<SeatCellVM> Seats { get; set; } = new();
    }

    public class SeatCellVM
    {
        public long FlightSeatId { get; set; }
        public string SeatNumber { get; set; } = null!;
        public int Row { get; set; }
        public char Column { get; set; }
        public CabinClass Cabin { get; set; }
        public bool IsWindow { get; set; }
        public bool IsAisle { get; set; }
        public bool IsExitRow { get; set; }
        public string Status { get; set; } = null!;
        public decimal Price { get; set; }
        public bool IsMine { get; set; }
        public bool IsSelected { get; set; }
    }
}
