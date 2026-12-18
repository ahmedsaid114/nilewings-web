using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AirportsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new AdminAirportsVM();

            // Airports come from the model layer, so the table stays empty.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AirportFormVM form)
        {
            if (!ModelState.IsValid)
            {
                var model = new AdminAirportsVM { Form = form };
                return View("Index", model);
            }

            TempData["Error_Notification"] =
                "Nothing was saved. Airports belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }
    }
}
