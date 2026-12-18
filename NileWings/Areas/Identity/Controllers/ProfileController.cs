using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public ProfileController(INileWingsStore store, ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _loyaltyRepository = loyaltyRepository;
        }

        public async Task<IActionResult> Index()
        {
            var user = CurrentUser();
            if (user is null) return Challenge();

            var account = await _loyaltyRepository.GetWithTierAsync(user.Id);

            return View(new ProfileVM
            {
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                NationalId = user.NationalId,
                DateOfBirth = user.DateOfBirth,
                TierName = account?.Tier?.Name ?? "Blue",
                PointsBalance = account?.PointsBalance ?? 0,
                LifetimePoints = account?.LifetimePoints ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProfileVM profileVM)
        {
            var user = CurrentUser();
            if (user is null) return Challenge();

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), profileVM);
            }

            user.Name = profileVM.Name.Trim();
            user.PhoneNumber = profileVM.PhoneNumber;
            user.Address = profileVM.Address;
            user.NationalId = profileVM.NationalId;
            user.DateOfBirth = profileVM.DateOfBirth;
            await _store.CommitAsync();

            TempData["Successful_Notification"] = "Profile saved";
            return RedirectToAction(nameof(Index));
        }

        private ApplicationUser? CurrentUser()
        {
            var id = User.GetUserId();
            return id is null ? null : _store.Users.FirstOrDefault(u => u.Id == id);
        }
    }
}
