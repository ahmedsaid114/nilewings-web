using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginVM form, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            // Signing in needs the user table, which the model layer owns. The form validates and
            // comes back with a notice instead of pretending to authenticate.
            TempData["Error_Notification"] =
                "Accounts come with the model layer, so sign-in is not available in this build.";

            ViewData["ReturnUrl"] = returnUrl;
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterVM form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            TempData["Error_Notification"] =
                "Nothing was saved. Accounts come with the model layer, so registration is not available in this build.";

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
