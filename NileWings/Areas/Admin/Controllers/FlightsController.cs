using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Agent")]
    public class FlightsController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IFlightRepository _flightRepository;

        public FlightsController(INileWingsStore store, IFlightRepository flightRepository)
        {
            _store = store;
            _flightRepository = flightRepository;
        }

        public async Task<IActionResult> Index(DateOnly? date)
        {
            var day = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var (start, end) = AirportTime.DayRangeUtc(day);

            var flights = _store.Flights
                .Where(f => f.DepartureUtc >= start && f.DepartureUtc < end)
                .OrderBy(f => f.DepartureUtc)
                .ToList();

            var vm = new AdminFlightsVM { Date = day };

            foreach (var flight in flights)
            {
                var (total, taken) = await _flightRepository.SeatCountsAsync(flight.Id);
                var sold = _store.FlightSeats.Count(s => s.FlightId == flight.Id && s.Status == SeatStatus.Booked);
                var revenue = _store.Bookings
                    .Where(b => b.FlightId == flight.Id && b.Status != BookingStatus.Cancelled)
                    .Sum(b => b.TotalAmount);

                vm.Flights.Add(new AdminFlightRowVM
                {
                    Id = flight.Id,
                    FlightNumber = flight.FlightNumber,
                    OriginCode = flight.Route?.Origin?.Code ?? "-",
                    DestinationCode = flight.Route?.Destination?.Code ?? "-",
                    DepartureUtc = flight.DepartureUtc,
                    ArrivalUtc = flight.ArrivalUtc,
                    AircraftModel = flight.Aircraft?.Model ?? "-",
                    Gate = flight.Gate,
                    Status = flight.Status,
                    SeatsSold = sold,
                    TotalSeats = total,
                    OccupancyPercent = total == 0 ? 0 : (int)Math.Round(sold * 100.0 / total),
                    Revenue = Math.Round(revenue, 2)
                });
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, FlightStatus status, string? gate)
        {
            var flight = _store.Flights.FirstOrDefault(f => f.Id == id);
            if (flight is null) return NotFound();

            var old = $"{flight.Status}|{flight.Gate}";
            flight.Status = status;
            if (!string.IsNullOrWhiteSpace(gate)) flight.Gate = gate;

            await _store.AddAsync(new AuditLog
            {
                UserId = User.GetUserId(),
                Action = "Flight.StatusChange",
                EntityName = nameof(Flight),
                EntityId = id.ToString(),
                OldValues = old,
                NewValues = $"{flight.Status}|{flight.Gate}",
                At = DateTime.UtcNow
            });
            await _store.CommitAsync();

            TempData["Successful_Notification"] = $"Flight {flight.FlightNumber} updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
