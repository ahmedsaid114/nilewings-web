using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Agent")]
    public class BookingsController : Controller
    {
        private readonly INileWingsStore _store;

        public BookingsController(INileWingsStore store)
        {
            _store = store;
        }

        public IActionResult Index(string? search)
        {
            var bookings = _store.Bookings.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToUpper();
                bookings = bookings.Where(b =>
                    b.Pnr.Contains(term)
                    || b.ContactEmail.ToUpper().Contains(term)
                    || b.ContactPhone.Contains(term)
                    || (b.User?.Name.ToUpper().Contains(term) ?? false));
            }

            var vm = new AdminBookingsVM { Search = search };

            foreach (var booking in bookings.OrderByDescending(b => b.CreatedAt).Take(100))
            {
                var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
                vm.Bookings.Add(new AdminBookingRowVM
                {
                    Pnr = booking.Pnr,
                    CustomerName = booking.User?.Name ?? "-",
                    CustomerEmail = booking.ContactEmail,
                    Route = $"{flight?.Route?.Origin?.Code} -> {flight?.Route?.Destination?.Code}",
                    DepartureUtc = flight?.DepartureUtc ?? booking.CreatedAt,
                    FlightNumber = flight?.FlightNumber ?? "-",
                    Cabin = booking.CabinClass.ToString(),
                    Status = booking.Status.ToString(),
                    Passengers = booking.Passengers.Count,
                    TotalAmount = booking.TotalAmount,
                    CreatedAt = booking.CreatedAt
                });
            }

            return View(vm);
        }
    }
}
