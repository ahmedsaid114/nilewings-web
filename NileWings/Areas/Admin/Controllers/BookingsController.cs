using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookingsController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? search)
        {
            var model = new AdminBookingsVM { Search = search };

            // Bookings come from the model layer, so the table stays empty.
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
    }
}
