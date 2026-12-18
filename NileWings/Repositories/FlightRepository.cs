using NileWings.Utilities;

namespace NileWings.Repositories
{
    public class FlightRepository : Repository<Flight>, IFlightRepository
    {
        public FlightRepository(INileWingsStore store) : base(store)
        {
        }

        public async Task<IEnumerable<Flight>> SearchAsync(string fromCode, string toCode, DateOnly date)
        {
            var route = _store.Routes.FirstOrDefault(r =>
                r.Origin!.Code == fromCode.ToUpper() && r.Destination!.Code == toCode.ToUpper());
            if (route is null) return Enumerable.Empty<Flight>();

            var (startUtc, endUtc) = AirportTime.DayRangeUtc(date);
            return await Task.FromResult(_store.Flights
                .Where(f => f.RouteId == route.Id
                            && f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc
                            && f.Status != FlightStatus.Cancelled)
                .OrderBy(f => f.DepartureUtc)
                .ToList());
        }

        public async Task<IEnumerable<Flight>> GetForRouteAsync(int routeId, DateTime fromUtc, DateTime toUtc)
        {
            return await Task.FromResult(_store.Flights
                .Where(f => f.RouteId == routeId
                            && f.DepartureUtc >= fromUtc && f.DepartureUtc < toUtc
                            && f.Status != FlightStatus.Cancelled)
                .OrderBy(f => f.DepartureUtc)
                .ToList());
        }

        public async Task<Flight?> GetWithDetailsAsync(int id)
        {
            return await Task.FromResult(_store.Flights.FirstOrDefault(f => f.Id == id));
        }

        public async Task<(int Total, int Taken)> SeatCountsAsync(int flightId)
        {
            var seats = _store.FlightSeats.Where(s => s.FlightId == flightId).ToList();
            return await Task.FromResult((seats.Count, seats.Count(s => s.Status != SeatStatus.Available)));
        }

        public async Task<IEnumerable<FlightSeat>> GetSeatsAsync(int flightId)
        {
            return await Task.FromResult(_store.FlightSeats
                .Where(s => s.FlightId == flightId)
                .OrderBy(s => s.Seat!.RowNumber).ThenBy(s => s.Seat!.ColumnLetter)
                .ToList());
        }

        /// <summary>
        /// The double-booking guard: one conditional update, so two customers pressing the same seat
        /// at the same millisecond cannot both win.
        /// </summary>
        public async Task<bool> HoldSeatAsync(long flightSeatId, int flightId, Guid userId, DateTime holdUntilUtc)
        {
            var rows = await _store.UpdateFlightSeatsAsync(
                s => s.Id == flightSeatId && s.FlightId == flightId && s.Status == SeatStatus.Available,
                s =>
                {
                    s.Status = SeatStatus.Held;
                    s.HeldByUserId = userId;
                    s.HeldUntilUtc = holdUntilUtc;
                });
            return rows > 0;
        }

        public async Task<bool> BookSeatAsync(long flightSeatId, int flightId, Guid userId)
        {
            var now = DateTime.UtcNow;
            var rows = await _store.UpdateFlightSeatsAsync(
                s => s.Id == flightSeatId && s.FlightId == flightId
                     && (s.Status == SeatStatus.Available
                         || (s.Status == SeatStatus.Held && s.HeldByUserId == userId && s.HeldUntilUtc > now)),
                s =>
                {
                    s.Status = SeatStatus.Booked;
                    s.HeldByUserId = userId;
                    s.HeldUntilUtc = null;
                });
            return rows > 0;
        }

        public async Task ReleaseSeatsAsync(IEnumerable<long> seatIds)
        {
            var ids = seatIds.ToList();
            if (ids.Count == 0) return;

            await _store.UpdateFlightSeatsAsync(
                s => ids.Contains(s.Id),
                s =>
                {
                    s.Status = SeatStatus.Available;
                    s.HeldByUserId = null;
                    s.HeldUntilUtc = null;
                });
        }

        public async Task<int> ReleaseExpiredHoldsAsync(DateTime nowUtc)
        {
            return await _store.UpdateFlightSeatsAsync(
                s => s.Status == SeatStatus.Held && s.HeldUntilUtc != null && s.HeldUntilUtc < nowUtc,
                s =>
                {
                    s.Status = SeatStatus.Available;
                    s.HeldByUserId = null;
                    s.HeldUntilUtc = null;
                });
        }

        public async Task<IEnumerable<Flight>> GetUpcomingAsync(int count)
        {
            var now = DateTime.UtcNow;
            return await Task.FromResult(_store.Flights
                .Where(f => f.DepartureUtc >= now && f.Status != FlightStatus.Cancelled)
                .OrderBy(f => f.DepartureUtc)
                .Take(count)
                .ToList());
        }
    }
}
