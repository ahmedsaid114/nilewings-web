namespace NileWings.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private const string PnrAlphabet = "ACDEFGHJKLMNPQRSTUVWXYZ23456789";

        public BookingRepository(INileWingsStore store) : base(store)
        {
        }

        public async Task<Booking?> GetByPnrAsync(string pnr)
        {
            var key = (pnr ?? string.Empty).Trim().ToUpper();
            return await Task.FromResult(_store.Bookings.FirstOrDefault(b => b.Pnr == key));
        }

        public async Task<IEnumerable<Booking>> GetForUserAsync(Guid userId)
        {
            return await Task.FromResult(_store.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList());
        }

        public async Task<string> NewPnrAsync()
        {
            for (var attempt = 0; attempt < 20; attempt++)
            {
                var chars = new char[6];
                for (var i = 0; i < 6; i++) chars[i] = PnrAlphabet[Random.Shared.Next(PnrAlphabet.Length)];
                var pnr = new string(chars);
                if (!_store.Bookings.Any(b => b.Pnr == pnr)) return await Task.FromResult(pnr);
            }
            throw new DomainException("Could not allocate a booking reference.", 500);
        }
    }
}
