using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class FlightsController : Controller
    {
        [HttpGet]
        public IActionResult Search(SearchVM criteria)
        {
            var model = new FlightSearchVM
            {
                Criteria = criteria ?? new SearchVM()
            };

            // Flights and the fare strip are supplied by the model layer, so both stay empty here.
            return View(model);
        }
    }
}
