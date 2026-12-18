using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IBookingRepository _bookingRepository;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public TicketsController(INileWingsStore store, IBookingRepository bookingRepository, ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _bookingRepository = bookingRepository;
            _loyaltyRepository = loyaltyRepository;
        }

        public async Task<IActionResult> BoardingPass(string pnr)
        {
            var booking = await _bookingRepository.GetByPnrAsync(pnr);
            if (booking is null) return NotFound();

            var isStaff = User.IsInRole(CD.ADMIN_ROLE) || User.IsInRole(CD.AGENT_ROLE);
            if (!isStaff && booking.UserId != User.GetUserId()) return Forbid();

            var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
            var ticket = _store.Tickets.FirstOrDefault(t => t.BookingId == booking.Id);
            var passenger = ticket is null ? null : _store.Passengers.FirstOrDefault(p => p.Id == ticket.PassengerId);
            var seat = ticket?.FlightSeatId is null ? null : _store.FlightSeats.FirstOrDefault(s => s.Id == ticket.FlightSeatId);
            var account = await _loyaltyRepository.GetWithTierAsync(booking.UserId);

            var vm = new BoardingPassVM
            {
                Pnr = booking.Pnr,
                PassengerName = passenger is null ? booking.ContactEmail : $"{passenger.FirstName} {passenger.LastName}".ToUpper(),
                TicketNumber = ticket?.TicketNumber ?? "-",
                FlightNumber = flight?.FlightNumber ?? "-",
                OriginCode = flight?.Route?.Origin?.Code ?? "-",
                OriginCity = flight?.Route?.Origin?.City ?? "-",
                DestinationCode = flight?.Route?.Destination?.Code ?? "-",
                DestinationCity = flight?.Route?.Destination?.City ?? "-",
                DepartureUtc = flight?.DepartureUtc ?? booking.CreatedAt,
                ArrivalUtc = flight?.ArrivalUtc ?? booking.CreatedAt,
                DurationMin = flight is null ? 0 : (int)Math.Round((flight.ArrivalUtc - flight.DepartureUtc).TotalMinutes),
                AircraftModel = flight?.Aircraft?.Model ?? "-",
                Gate = flight?.Gate,
                SeatNumber = seat?.Seat?.SeatNumber ?? "-",
                Cabin = booking.CabinClass.ToString(),
                TierName = account?.Tier?.Name ?? "Blue"
            };
            vm.QrPayload = QrPayload(vm);
            return View(vm);
        }

        public async Task<IActionResult> Qr(string pnr)
        {
            var booking = await _bookingRepository.GetByPnrAsync(pnr);
            if (booking is null) return NotFound();

            var isStaff = User.IsInRole(CD.ADMIN_ROLE) || User.IsInRole(CD.AGENT_ROLE);
            if (!isStaff && booking.UserId != User.GetUserId()) return Forbid();

            var flight = booking.Flight ?? _store.Flights.FirstOrDefault(f => f.Id == booking.FlightId);
            var ticket = _store.Tickets.FirstOrDefault(t => t.BookingId == booking.Id);
            var seat = ticket?.FlightSeatId is null ? null : _store.FlightSeats.FirstOrDefault(s => s.Id == ticket.FlightSeatId);

            var payload = $"NILEWINGS|{booking.Pnr}|{flight?.FlightNumber}|" +
                          $"{flight?.Route?.Origin?.Code}-{flight?.Route?.Destination?.Code}|{seat?.Seat?.SeatNumber}";
            return File(QrCodeGenerator.Png(payload), "image/png");
        }

        private static string QrPayload(BoardingPassVM vm) =>
            $"NILEWINGS|{vm.Pnr}|{vm.FlightNumber}|{vm.OriginCode}-{vm.DestinationCode}|{vm.SeatNumber}";
    }
}
