namespace NileWings.Repositories
{
    public interface IFlightRepository : IRepository<Flight>
    {
        Task<IEnumerable<Flight>> SearchAsync(string fromCode, string toCode, DateOnly date);
        Task<IEnumerable<Flight>> GetForRouteAsync(int routeId, DateTime fromUtc, DateTime toUtc);
        Task<Flight?> GetWithDetailsAsync(int id);
        Task<(int Total, int Taken)> SeatCountsAsync(int flightId);
        Task<IEnumerable<FlightSeat>> GetSeatsAsync(int flightId);
        Task<bool> HoldSeatAsync(long flightSeatId, int flightId, Guid userId, DateTime holdUntilUtc);
        Task<bool> BookSeatAsync(long flightSeatId, int flightId, Guid userId);
        Task ReleaseSeatsAsync(IEnumerable<long> seatIds);
        Task<int> ReleaseExpiredHoldsAsync(DateTime nowUtc);
        Task<IEnumerable<Flight>> GetUpcomingAsync(int count);
    }
}
