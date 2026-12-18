namespace NileWings.Repositories
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking?> GetByPnrAsync(string pnr);
        Task<IEnumerable<Booking>> GetForUserAsync(Guid userId);
        Task<string> NewPnrAsync();
    }
}
