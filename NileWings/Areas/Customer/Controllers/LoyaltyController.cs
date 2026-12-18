using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class LoyaltyController : Controller
    {
        public IActionResult Index()
        {
            var model = new RewardsVM();

            // Points, tier and the ledger come from the loyalty tables, which the model layer owns.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Redeem(int points)
        {
            TempData["Error_Notification"] =
                "Nothing was redeemed. Loyalty accounts belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }
    }
}
