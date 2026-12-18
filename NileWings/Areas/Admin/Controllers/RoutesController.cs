using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoutesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new AdminRoutesVM();

            // Routes and the airport picker come from the model layer, so both stay empty.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RouteFormVM form)
        {
            if (!ModelState.IsValid)
            {
                var model = new AdminRoutesVM { Form = form };
                return View("Index", model);
            }

            TempData["Error_Notification"] =
                "Nothing was saved. Routes belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int routeId)
        {
            TempData["Error_Notification"] =
                "Nothing changed. Routes belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }
    }
}
