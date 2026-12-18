namespace NileWings.Models
{
    public class Aircraft
    {
        public int Id { get; set; }
        public string TailNumber { get; set; } = null!;
        public string Model { get; set; } = null!;
        public short EconomySeats { get; set; }
        public short BusinessSeats { get; set; }
        /// <summary>Seat letters per side of the aisle, e.g. "3-3" for economy.</summary>
        public string SeatLayout { get; set; } = "3-3";
        public AircraftStatus Status { get; set; } = AircraftStatus.Active;

        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}
