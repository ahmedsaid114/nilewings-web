using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class RoutesController : Controller
    {
        public IActionResult Index()
        {
            var model = new PopularRoutesVM();

            // The published route list comes from the model layer, so the table stays empty.
            return View(model);
        }
    }
}
