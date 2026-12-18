namespace NileWings.Repositories
{
    public interface ILoyaltyRepository : IRepository<LoyaltyAccount>
    {
        Task<LoyaltyAccount?> GetWithTierAsync(Guid userId);
        Task<LoyaltyAccount?> EnsureAccountAsync(Guid userId);
        Task<int> EarnAsync(Guid userId, int? bookingId, decimal distanceKm, CabinClass cabin, int passengerCount, string note);
        Task RedeemAsync(Guid userId, int bookingId, int points);
        Task ReverseBookingAsync(Guid userId, int bookingId);
        Task<(IEnumerable<PointTransaction> Items, int Total)> GetTransactionsAsync(Guid userId, int page, int pageSize);
    }
}
