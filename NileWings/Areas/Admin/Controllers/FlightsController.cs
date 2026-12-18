using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FlightsController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? search, FlightStatus? status)
        {
            var model = new AdminFlightsVM
            {
                Search = search,
                Status = status
            };

            // Scheduled flights come from the model layer, so the table stays empty.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(FlightStatusFormVM form)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error_Notification"] = "Pick a flight and a status first.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error_Notification"] =
                "Nothing was updated. Flights belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }
    }
}
