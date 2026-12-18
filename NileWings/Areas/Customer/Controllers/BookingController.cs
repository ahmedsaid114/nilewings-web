using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class BookingController : Controller
    {
        [HttpGet]
        public IActionResult SeatMap(int flightId, CabinClass cabin = CabinClass.Economy, int passengers = 1)
        {
            var model = new SeatMapVM
            {
                FlightId = flightId,
                Cabin = cabin,
                PassengerCount = Math.Clamp(passengers, 1, CD.MAX_PASSENGERS)
            };

            // The seat map comes from the model layer, so the cabin renders with no rows.
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Hold(SeatMapVM form)
        {
            if (!ModelState.IsValid)
            {
                return View("SeatMap", form);
            }

            TempData["Error_Notification"] =
                "Seats are not held yet: the seat map and booking tables belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Checkout), new { flightId = form.FlightId });
        }

        [HttpGet]
        public IActionResult Checkout(int flightId)
        {
            var model = new CheckoutVM
            {
                FlightId = flightId,
                Passengers = new List<PassengerInputVM> { new() }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutVM form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            TempData["Error_Notification"] =
                "Nothing was saved. The booking, passenger and payment tables belong to the model layer, which is not part of this project.";

            return RedirectToAction(nameof(Checkout), new { flightId = form.FlightId });
        }
    }
}
