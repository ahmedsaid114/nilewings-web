using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class TripsController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IBookingRepository _bookingRepository;
        private readonly IFlightRepository _flightRepository;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public TripsController(
            INileWingsStore store,
            IBookingRepository bookingRepository,
            IFlightRepository flightRepository,
            ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _bookingRepository = bookingRepository;
            _flightRepository = flightRepository;
            _loyaltyRepository = loyaltyRepository;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId();
            if (userId is null) return Challenge();

            var bookings = (await _bookingRepository.GetForUserAsync(userId.Value)).ToList();
            var vm = new MyTripsVM();
            var now = DateTime.UtcNow;

            foreach (var booking in bookings)
            {
                var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
                var ticket = _store.Tickets.FirstOrDefault(t => t.BookingId == booking.Id);
                var seat = ticket?.FlightSeatId is null ? null : _store.FlightSeats.FirstOrDefault(s => s.Id == ticket.FlightSeatId);
                var hoursToDeparture = flight is null ? 0 : (flight.DepartureUtc - now).TotalHours;

                var row = new TripRowVM
                {
                    Pnr = booking.Pnr,
                    OriginCode = flight?.Route?.Origin?.Code ?? "-",
                    DestinationCode = flight?.Route?.Destination?.Code ?? "-",
                    OriginCity = flight?.Route?.Origin?.City ?? "-",
                    DestinationCity = flight?.Route?.Destination?.City ?? "-",
                    FlightNumber = flight?.FlightNumber ?? "-",
                    DepartureUtc = flight?.DepartureUtc ?? booking.CreatedAt,
                    ArrivalUtc = flight?.ArrivalUtc ?? booking.CreatedAt,
                    Status = booking.Status.ToString(),
                    Seat = seat?.Seat?.SeatNumber ?? "-",
                    Cabin = booking.CabinClass.ToString(),
                    TotalAmount = booking.TotalAmount,
                    PointsEarned = booking.PointsEarned,
                    CanCheckIn = booking.Status == BookingStatus.Confirmed && hoursToDeparture is <= 24 and >= 1,
                    CanCancel = booking.Status is BookingStatus.Pending or BookingStatus.Confirmed or BookingStatus.CheckedIn,
                    CanPay = booking.Status == BookingStatus.Pending && booking.ExpiresAt > now
                };

                if (booking.Status is BookingStatus.Cancelled or BookingStatus.Completed or BookingStatus.Expired)
                    vm.Past.Add(row);
                else
                    vm.Upcoming.Add(row);
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(string pnr)
        {
            var booking = await LoadOwnBookingAsync(pnr);
            if (booking is null) return NotFound();

            var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
            var hours = flight is null ? 0 : (flight.DepartureUtc - DateTime.UtcNow).TotalHours;

            if (booking.Status != BookingStatus.Confirmed)
                TempData["Error_Notification"] = $"Only confirmed bookings can be checked in (this one is {booking.Status}).";
            else if (hours > 24)
                TempData["Error_Notification"] = "Check-in opens 24 hours before departure.";
            else if (hours < 1)
                TempData["Error_Notification"] = "Check-in closed one hour before departure.";
            else
            {
                foreach (var ticket in _store.Tickets.Where(t => t.BookingId == booking.Id))
                {
                    ticket.Status = TicketStatus.CheckedIn;
                    ticket.CheckedInAt = DateTime.UtcNow;
                }
                booking.Status = BookingStatus.CheckedIn;
                await _store.CommitAsync();
                TempData["Successful_Notification"] = $"Checked in for {booking.Pnr}.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(string pnr)
        {
            var booking = await LoadOwnBookingAsync(pnr);
            if (booking is null) return NotFound();

            if (booking.Status is BookingStatus.Cancelled or BookingStatus.Completed or BookingStatus.Expired)
            {
                TempData["Error_Notification"] = $"This booking is already {booking.Status}.";
                return RedirectToAction(nameof(Index));
            }

            var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
            var hours = flight is null ? 0 : (flight.DepartureUtc - DateTime.UtcNow).TotalHours;

            var policies = _store.CancellationPolicies.OrderByDescending(p => p.MinHoursBeforeDeparture).ToList();
            var policy = policies.FirstOrDefault(p => hours >= p.MinHoursBeforeDeparture) ?? policies.LastOrDefault();
            var refundPercent = booking.Status == BookingStatus.Pending ? (byte)100 : policy?.RefundPercent ?? 0;
            var refundable = booking.Status == BookingStatus.Pending
                ? 0m
                : Math.Round(booking.TotalAmount * refundPercent / 100m, 2);

            var seatIds = _store.Tickets.Where(t => t.BookingId == booking.Id && t.FlightSeatId != null)
                .Select(t => t.FlightSeatId!.Value).ToList();
            await _flightRepository.ReleaseSeatsAsync(seatIds);

            foreach (var ticket in _store.Tickets.Where(t => t.BookingId == booking.Id))
                ticket.Status = refundable > 0 ? TicketStatus.Refunded : TicketStatus.Cancelled;

            foreach (var payment in _store.Payments.Where(p => p.BookingId == booking.Id && p.Status == PaymentStatus.Succeeded))
            {
                if (refundable > 0)
                {
                    payment.RefundedAmount = refundable;
                    payment.Status = refundable >= payment.Amount ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;
                }
            }

            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.UtcNow;
            await _store.CommitAsync();
            await _loyaltyRepository.ReverseBookingAsync(booking.UserId, booking.Id);

            TempData["Successful_Notification"] =
                $"Booking {booking.Pnr} cancelled. Refund: {refundable:0.00} EGP ({refundPercent}%).";
            return RedirectToAction(nameof(Index));
        }

        private async Task<Booking?> LoadOwnBookingAsync(string pnr)
        {
            var booking = await _bookingRepository.GetByPnrAsync(pnr);
            if (booking is null) return null;
            if (booking.UserId != User.GetUserId()) return null;
            return booking;
        }
    }
}
