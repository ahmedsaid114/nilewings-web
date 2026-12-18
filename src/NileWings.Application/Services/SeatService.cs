using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Enums;

namespace NileWings.Application.Services;

public interface ISeatService
{
    Task<SeatMapDto> GetMapAsync(int flightId, Guid? userId, CancellationToken ct = default);
    Task<DateTime> HoldAsync(int flightId, long flightSeatId, Guid userId, CancellationToken ct = default);
    Task ReleaseAsync(int flightId, long flightSeatId, Guid userId, CancellationToken ct = default);
    Task ReleaseExpiredAsync(CancellationToken ct = default);
}

public sealed class SeatService(INileWingsStore store, IPricingService pricing, IClock clock) : ISeatService
{
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(15);

    public async Task<SeatMapDto> GetMapAsync(int flightId, Guid? userId, CancellationToken ct = default)
    {
        var flight = await store.Flights
            
            
            .FirstOrDefaultAsync(f => f.Id == flightId, ct)
            ?? throw DomainException.NotFound("Flight");

        var seats = await store.FlightSeats
            .Where(s => s.FlightId == flightId)
            .OrderBy(s => s.Seat.RowNumber).ThenBy(s => s.Seat.ColumnLetter)
            .ToListAsync(ct);

        var now = clock.UtcNow;
        var config = await pricing.LoadConfigAsync(userId, ct);
        var taken = seats.Count(s => s.Status != SeatStatus.Available);
        var day = DateOnly.FromDateTime(flight.DepartureUtc);

        var cabinPrice = new Dictionary<CabinClass, decimal>();
        foreach (var cabin in new[] { CabinClass.Economy, CabinClass.Business })
        {
            cabinPrice[cabin] = FareCalculator.Calculate(config, cabin, flight.Route.DistanceKm, day,
                flight.RouteId, seats.Count, taken, [PassengerType.Adult]).Total;
        }

        var mapped = seats.Select(s =>
        {
            var mine = s.Status == SeatStatus.Held && s.HeldByUserId == userId && s.HeldUntilUtc > now;
            var status = s.Status == SeatStatus.Held && s.HeldUntilUtc <= now ? "Available" : s.Status.ToString();
            return new SeatMapSeat(s.Id, s.Seat.SeatNumber, s.Seat.RowNumber, s.Seat.ColumnLetter,
                s.Seat.CabinClass, s.Seat.IsWindow, s.Seat.IsAisle, s.Seat.IsExitRow,
                status, cabinPrice[s.Seat.CabinClass], mine);
        }).ToList();

        var businessRows = seats.Where(s => s.Seat.CabinClass == CabinClass.Business).Select(s => (int)s.Seat.RowNumber).DefaultIfEmpty(0).Max();
        var economyRows = seats.Where(s => s.Seat.CabinClass == CabinClass.Economy).Select(s => (int)s.Seat.RowNumber).DefaultIfEmpty(0).Max();

        var heldUntil = seats.Where(s => s.HeldByUserId == userId && s.HeldUntilUtc > now)
            .Select(s => s.HeldUntilUtc).DefaultIfEmpty(null).Min();

        return new SeatMapDto(flight.Id, flight.FlightNumber, flight.Route.Origin.Code, flight.Route.Destination.Code,
            flight.Aircraft.Model, businessRows, economyRows, "2-2", "3-3", mapped, heldUntil);
    }

    /// <summary>
    /// One atomic UPDATE guarded by "still available". Two customers pressing the same seat at the
    /// same millisecond: exactly one gets a row back, the other gets 0 and is told the seat is gone.
    /// </summary>
    public async Task<DateTime> HoldAsync(int flightId, long flightSeatId, Guid userId, CancellationToken ct = default)
    {
        var until = clock.UtcNow.Add(HoldDuration);

        var rows = await store.UpdateFlightSeatsAsync(
            x => x.Id == flightSeatId && x.FlightId == flightId && x.Status == SeatStatus.Available,
            x =>
            {
                x.Status = SeatStatus.Held;
                x.HeldByUserId = userId;
                x.HeldUntilUtc = until;
            }, ct);

        if (rows == 0)
        {
            // Already yours and still ticking? Refresh the clock instead of failing.
            var mine = await store.FlightSeats
                .FirstOrDefaultAsync(x => x.Id == flightSeatId && x.FlightId == flightId, ct);
            if (mine is not null && mine.HeldByUserId == userId && mine.HeldUntilUtc > clock.UtcNow)
                return mine.HeldUntilUtc!.Value;

            throw DomainException.Conflict("That seat was just taken. Please pick another one.");
        }

        return until;
    }

    public async Task ReleaseAsync(int flightId, long flightSeatId, Guid userId, CancellationToken ct = default)
    {
        await store.UpdateFlightSeatsAsync(
            x => x.Id == flightSeatId && x.FlightId == flightId
                 && x.Status == SeatStatus.Held && x.HeldByUserId == userId,
            x =>
            {
                x.Status = SeatStatus.Available;
                x.HeldByUserId = null;
                x.HeldUntilUtc = null;
            }, ct);
    }

    /// <summary>Background job: expired holds and abandoned pending bookings go back on sale.</summary>
    public async Task ReleaseExpiredAsync(CancellationToken ct = default)
    {
        var now = clock.UtcNow;

        await store.UpdateFlightSeatsAsync(
            x => x.Status == SeatStatus.Held && x.HeldUntilUtc != null && x.HeldUntilUtc < now,
            x =>
            {
                x.Status = SeatStatus.Available;
                x.HeldByUserId = null;
                x.HeldUntilUtc = null;
            }, ct);

        var expired = await store.Bookings
            .Where(b => b.Status == BookingStatus.Pending && b.ExpiresAt != null && b.ExpiresAt < now)
            .Select(b => b.Id)
            .ToListAsync(ct);

        if (expired.Count == 0) return;

        var seatIds = await store.Tickets
            .Where(t => t.FlightSeatId != null && expired.Contains(t.BookingId))
            .Select(t => t.FlightSeatId!.Value)
            .ToListAsync(ct);

        if (seatIds.Count > 0)
        {
            await store.UpdateFlightSeatsAsync(
                s => seatIds.Contains(s.Id),
                s =>
                {
                    s.Status = SeatStatus.Available;
                    s.HeldByUserId = null;
                    s.HeldUntilUtc = null;
                }, ct);
        }

        foreach (var id in expired)
        {
            var booking = await store.Bookings.FirstAsync(b => b.Id == id, ct);
            booking.Status = BookingStatus.Expired;
        }
        await store.SaveChangesAsync(ct);
    }
}
