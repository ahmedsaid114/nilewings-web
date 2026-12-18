using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class TripsController : Controller
    {
        public IActionResult Index()
        {
            var model = new MyTripsVM
            {
                IsSignedIn = User.Identity?.IsAuthenticated == true
            };

            // Upcoming and past trips come from the bookings table, which the model layer owns.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(string pnr)
        {
            TempData["Error_Notification"] =
                "Nothing was cancelled. Bookings belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckIn(string pnr)
        {
            TempData["Error_Notification"] =
                "Check-in is not available yet: the ticket and booking tables belong to the model layer.";

            return RedirectToAction(nameof(Index));
        }
    }
}
