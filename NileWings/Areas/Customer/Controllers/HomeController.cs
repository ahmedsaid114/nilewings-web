using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new HomeVM
            {
                Search = new SearchVM { Date = DateTime.Today.AddDays(1) }
            };

            // The airport list comes from the model layer, which is not part of this project.
            return View(model);
        }

        public IActionResult Error() =>
            View("~/Views/Shared/Error.cshtml", new ErrorVM { RequestId = HttpContext.TraceIdentifier });
    }
}
