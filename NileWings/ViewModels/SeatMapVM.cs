using System.ComponentModel.DataAnnotations;

namespace NileWings.ViewModels
{
    public class SeatMapVM
    {
        public int FlightId { get; set; }
        public string? FlightNumber { get; set; }
        public CabinClass Cabin { get; set; } = CabinClass.Economy;

        [Range(1, 9)]
        public int PassengerCount { get; set; } = 1;

        public int HoldMinutes { get; set; } = CD.SEAT_HOLD_MINUTES;

        /// <summary>Cabin rows. Empty until the model layer supplies aircraft and seat maps.</summary>
        public List<SeatRowVM> Rows { get; set; } = new();

        public List<string> SelectedSeats { get; set; } = new();
    }

    public class SeatRowVM
    {
        public int RowNumber { get; set; }
        public List<SeatCellVM> Seats { get; set; } = new();
    }

    public class SeatCellVM
    {
        public long SeatId { get; set; }
        public string Label { get; set; } = null!;
        public string State { get; set; } = "free";
    }
}
