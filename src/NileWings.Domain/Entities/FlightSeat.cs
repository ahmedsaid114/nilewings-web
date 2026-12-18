using NileWings.Domain.Common;
using NileWings.Domain.Enums;

namespace NileWings.Domain.Entities;

/// <summary>Per-flight seat inventory. This is where double-booking is prevented.</summary>
public class FlightSeat : IHasRowVersion
{
    public long Id { get; set; }
    public int FlightId { get; set; }
    public int SeatId { get; set; }
    public SeatStatus Status { get; set; } = SeatStatus.Available;
    public Guid? HeldByUserId { get; set; }
    public DateTime? HeldUntilUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public Flight Flight { get; set; } = default!;
    public Seat Seat { get; set; } = default!;
}
