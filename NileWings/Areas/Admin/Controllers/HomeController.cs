using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new DashboardVM
            {
                Kpis = new List<KpiVM>
                {
                    new() { Label = "Bookings today", Value = "0", Note = "no booking table yet" },
                    new() { Label = "Revenue today", Value = "0", Unit = CD.CURRENCY, Note = "no payment table yet" },
                    new() { Label = "7-day load factor", Value = "0.0", Unit = "%", Note = "no flights yet" },
                    new() { Label = "Points issued today", Value = "0", Unit = "pts", Note = "no loyalty table yet" },
                    new() { Label = "Business cabin share", Value = "0.0", Unit = "%", Note = "no bookings yet" }
                }
            };

            // Route analytics and next departures are computed from bookings and flights, which the
            // model layer owns, so both lists stay empty here.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Simulate(DashboardVM form)
        {
            TempData["Error_Notification"] =
                "The simulator needs the pricing tables, which belong to the model layer, so no fare was calculated.";

            return RedirectToAction(nameof(Index));
        }
    }
}
