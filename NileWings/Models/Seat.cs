namespace NileWings.Models
{
    /// <summary>A physical seat on an aircraft. The cabin map is fixed per tail number.</summary>
    public class Seat
    {
        public int Id { get; set; }
        public int AircraftId { get; set; }
        public string SeatNumber { get; set; } = null!;
        public byte RowNumber { get; set; }
        public char ColumnLetter { get; set; }
        public CabinClass CabinClass { get; set; }
        public bool IsWindow { get; set; }
        public bool IsAisle { get; set; }
        public bool IsExitRow { get; set; }

        public Aircraft Aircraft { get; set; } = null!;
    }
}
