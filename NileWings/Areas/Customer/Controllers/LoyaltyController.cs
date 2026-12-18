using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class LoyaltyController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public LoyaltyController(INileWingsStore store, ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _loyaltyRepository = loyaltyRepository;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId();
            if (userId is null) return Challenge();

            var account = await _loyaltyRepository.EnsureAccountAsync(userId.Value);
            var vm = new RewardsVM();

            if (account is not null)
            {
                var tiers = _store.LoyaltyTiers.OrderBy(t => t.MinLifetimePoints).ToList();
                var next = tiers.FirstOrDefault(t => t.MinLifetimePoints > account.LifetimePoints);
                var currentIndex = tiers.FindIndex(t => t.Id == account.TierId);
                var floorPoints = currentIndex >= 0 ? tiers[currentIndex].MinLifetimePoints : 0;
                var ceiling = next?.MinLifetimePoints ?? Math.Max(account.LifetimePoints, 1);
                var span = Math.Max(ceiling - floorPoints, 1);
                var now = DateTime.UtcNow;
                var yearStart = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);

                vm = new RewardsVM
                {
                    TierName = account.Tier?.Name ?? "Blue",
                    PointsBalance = account.PointsBalance,
                    LifetimePoints = account.LifetimePoints,
                    ExpiringIn30Days = _store.PointTransactions
                        .Where(t => t.LoyaltyAccountId == account.Id && t.Type == PointTxnType.Earn
                                    && t.RemainingPoints > 0 && t.ExpiresAt != null && t.ExpiresAt <= now.AddDays(30))
                        .Sum(t => t.RemainingPoints),
                    FlightsThisYear = _store.Bookings.Count(b => b.UserId == userId.Value && b.CreatedAt >= yearStart
                                                                 && b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired),
                    NextTierName = next?.Name,
                    PointsToNextTier = next is null ? 0 : next.MinLifetimePoints - account.LifetimePoints,
                    EarnMultiplier = account.Tier?.EarnMultiplier ?? 1m,
                    FreeBaggageKg = account.Tier?.FreeBaggageKg ?? 0,
                    PerksEn = account.Tier?.PerksEn ?? string.Empty,
                    PerksAr = account.Tier?.PerksAr ?? string.Empty,
                    ProgressPercent = Math.Round(Math.Clamp((account.LifetimePoints - floorPoints) * 100m / span, 0m, 100m), 1)
                };

                var (items, _) = await _loyaltyRepository.GetTransactionsAsync(userId.Value, 1, 25);
                vm.Ledger = items.Select(t => new LedgerRowVM
                {
                    CreatedAt = t.CreatedAt,
                    Type = t.Type.ToString(),
                    Description = t.Note ?? t.Type.ToString(),
                    Points = t.Points,
                    BalanceAfter = t.BalanceAfter,
                    ExpiresAt = t.ExpiresAt
                }).ToList();
            }

            return View(vm);
        }
    }
}
