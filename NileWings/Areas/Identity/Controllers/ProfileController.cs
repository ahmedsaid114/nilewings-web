using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class ProfileController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new ProfileVM();

            // The profile is read from the user table, which the model layer owns.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(ProfileVM form)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", form);
            }

            TempData["Error_Notification"] =
                "Nothing was saved. Profiles belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Index));
        }
    }
}
