using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class BookingController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IFlightRepository _flightRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public BookingController(
            INileWingsStore store,
            IFlightRepository flightRepository,
            IBookingRepository bookingRepository,
            ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _flightRepository = flightRepository;
            _bookingRepository = bookingRepository;
            _loyaltyRepository = loyaltyRepository;
        }

        [HttpGet]
        public async Task<IActionResult> SeatMap(int flightId, CabinClass cabin = CabinClass.Economy, int passengers = 1)
        {
            var flight = await _flightRepository.GetWithDetailsAsync(flightId);
            if (flight is null) return NotFound();

            var seats = (await _flightRepository.GetSeatsAsync(flightId)).ToList();
            var config = FareCalculator.LoadConfig(_store, User.GetUserId());
            var (total, taken) = await _flightRepository.SeatCountsAsync(flightId);
            var day = AirportTime.LocalDate(flight.DepartureUtc);
            var now = DateTime.UtcNow;
            var userId = User.GetUserId();

            var economyPrice = 0m;
            var businessPrice = 0m;
            if (config is not null)
            {
                economyPrice = FareCalculator.Calculate(config, CabinClass.Economy, flight.Route!.DistanceKm, day,
                    flight.RouteId, total, taken, new List<PassengerType> { PassengerType.Adult }).Total;
                businessPrice = FareCalculator.Calculate(config, CabinClass.Business, flight.Route!.DistanceKm, day,
                    flight.RouteId, total, taken, new List<PassengerType> { PassengerType.Adult }).Total;
            }

            var vm = new SeatMapVM
            {
                FlightId = flight.Id,
                FlightNumber = flight.FlightNumber,
                OriginCode = flight.Route!.Origin!.Code,
                DestinationCode = flight.Route.Destination!.Code,
                AircraftModel = flight.Aircraft?.Model ?? "-",
                DepartureUtc = flight.DepartureUtc,
                Cabin = cabin,
                Passengers = Math.Clamp(passengers, 1, CD.MAX_PASSENGERS),
                HeldUntilUtc = seats.Where(s => s.HeldByUserId == userId && s.HeldUntilUtc > now)
                                    .Select(s => s.HeldUntilUtc).DefaultIfEmpty(null).Min()
            };

            foreach (var seat in seats)
            {
                if (seat.Seat is null) continue;
                var mine = seat.Status == SeatStatus.Held && seat.HeldByUserId == userId && seat.HeldUntilUtc > now;
                var status = seat.Status == SeatStatus.Held && seat.HeldUntilUtc <= now ? "Available" : seat.Status.ToString();

                vm.Seats.Add(new SeatCellVM
                {
                    FlightSeatId = seat.Id,
                    SeatNumber = seat.Seat.SeatNumber,
                    Row = seat.Seat.RowNumber,
                    Column = seat.Seat.ColumnLetter,
                    Cabin = seat.Seat.CabinClass,
                    IsWindow = seat.Seat.IsWindow,
                    IsAisle = seat.Seat.IsAisle,
                    IsExitRow = seat.Seat.IsExitRow,
                    Status = status,
                    Price = seat.Seat.CabinClass == CabinClass.Business ? businessPrice : economyPrice,
                    IsMine = mine
                });
            }

            vm.BusinessRows = seats.Where(s => s.Seat!.CabinClass == CabinClass.Business)
                                   .Select(s => (int)s.Seat!.RowNumber).DefaultIfEmpty(0).Max();
            vm.EconomyRows = seats.Where(s => s.Seat!.CabinClass == CabinClass.Economy)
                                  .Select(s => (int)s.Seat!.RowNumber).DefaultIfEmpty(0).Max();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeatMap(int flightId, CabinClass cabin, int passengers, List<long> selectedSeatIds)
        {
            var userId = User.GetUserId();
            if (userId is null) return Challenge();

            if (selectedSeatIds is null || selectedSeatIds.Count != Math.Clamp(passengers, 1, CD.MAX_PASSENGERS))
            {
                TempData["Error_Notification"] = $"Select exactly {Math.Clamp(passengers, 1, CD.MAX_PASSENGERS)} seat(s) to continue.";
                return RedirectToAction(nameof(SeatMap), new { flightId, cabin, passengers });
            }

            var holdUntil = DateTime.UtcNow.AddMinutes(CD.SEAT_HOLD_MINUTES);
            foreach (var seatId in selectedSeatIds.Distinct())
            {
                var held = await _flightRepository.HoldSeatAsync(seatId, flightId, userId.Value, holdUntil);
                if (!held)
                {
                    TempData["Error_Notification"] = "That seat was just taken. Please pick another one.";
                    return RedirectToAction(nameof(SeatMap), new { flightId, cabin, passengers });
                }
            }

            return RedirectToAction(nameof(Checkout), new
            {
                flightId,
                cabin,
                seats = string.Join(",", selectedSeatIds.Distinct())
            });
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int flightId, CabinClass cabin, string seats)
        {
            var flight = await _flightRepository.GetWithDetailsAsync(flightId);
            if (flight is null) return NotFound();

            var seatIds = (seats ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(long.Parse).ToList();
            if (seatIds.Count == 0)
            {
                TempData["Error_Notification"] = "Choose a seat first.";
                return RedirectToAction(nameof(SeatMap), new { flightId, cabin });
            }

            var vm = await BuildCheckoutAsync(flight, cabin, seatIds, null);
            if (vm is null)
            {
                TempData["Error_Notification"] = "Pricing is not configured yet, so this flight cannot be sold.";
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
            }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutVM checkoutVM)
        {
            var userId = User.GetUserId();
            if (userId is null) return Challenge();

            var flight = await _flightRepository.GetWithDetailsAsync(checkoutVM.FlightId);
            if (flight is null) return NotFound();

            var seatIds = checkoutVM.SeatIds ?? new List<long>();
            var vm = await BuildCheckoutAsync(flight, checkoutVM.Cabin, seatIds, checkoutVM);
            if (vm is null)
            {
                TempData["Error_Notification"] = "Pricing is not configured yet, so this flight cannot be sold.";
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Claim every seat, then write the booking. Nothing comes from the client except the
            // seat ids and the passenger details; the money is recomputed above.
            foreach (var seatId in seatIds)
            {
                var booked = await _flightRepository.BookSeatAsync(seatId, flight.Id, userId.Value);
                if (!booked)
                {
                    TempData["Error_Notification"] = "One of the selected seats was taken while you were booking. Please choose again.";
                    return RedirectToAction(nameof(SeatMap), new { flightId = flight.Id, cabin = checkoutVM.Cabin, passengers = seatIds.Count });
                }
            }

            var booking = new Booking
            {
                Pnr = await _bookingRepository.NewPnrAsync(),
                UserId = userId.Value,
                FlightId = flight.Id,
                CabinClass = checkoutVM.Cabin,
                Status = BookingStatus.Confirmed,
                FareTotal = vm.FareTotal,
                TaxTotal = vm.TaxTotal,
                PointsDiscount = vm.PointsDiscount,
                TotalAmount = vm.Total,
                PointsUsed = vm.PointsDiscount == 0m ? 0 : LoyaltyRules.PointsForDiscount(vm.PointsDiscount),
                PointsEarned = vm.PointsEarned,
                ContactEmail = checkoutVM.ContactEmail,
                ContactPhone = checkoutVM.ContactPhone,
                CreatedAt = DateTime.UtcNow,
                ConfirmedAt = DateTime.UtcNow
            };
            await _bookingRepository.AddAsync(booking);

            var seatsByNumber = vm.SeatLabels;
            for (var i = 0; i < vm.Passengers.Count; i++)
            {
                var input = vm.Passengers[i];
                var passenger = new Passenger
                {
                    BookingId = booking.Id,
                    FirstName = input.FirstName.Trim(),
                    LastName = input.LastName.Trim(),
                    Gender = Gender.Male,
                    DateOfBirth = input.DateOfBirth,
                    PassengerType = PassengerType.Adult,
                    DocumentType = DocumentType.NationalId,
                    DocumentNumber = input.DocumentNumber.Trim(),
                    Booking = booking
                };
                await _store.AddAsync(passenger);

                var ticket = new Ticket
                {
                    BookingId = booking.Id,
                    FlightId = flight.Id,
                    PassengerId = passenger.Id,
                    FlightSeatId = seatIds[i],
                    TicketNumber = $"NW-{DateTime.UtcNow.Year}-{Random.Shared.Next(1000000, 9999999)}",
                    CabinClass = checkoutVM.Cabin,
                    FareAmount = Math.Round(vm.FareTotal / vm.Passengers.Count, 2),
                    TaxAmount = Math.Round(vm.TaxTotal / vm.Passengers.Count, 2),
                    Status = TicketStatus.Issued,
                    BaggageAllowanceKg = checkoutVM.Cabin == CabinClass.Business ? (byte)30 : (byte)20,
                    Booking = booking,
                    Passenger = passenger
                };
                await _store.AddAsync(ticket);
            }

            await _store.AddAsync(new Payment
            {
                BookingId = booking.Id,
                Amount = vm.Total,
                Currency = CD.CURRENCY,
                Method = checkoutVM.PaymentMethod,
                Status = PaymentStatus.Succeeded,
                ProviderRef = $"mock_{Guid.NewGuid():N}",
                IdempotencyKey = Guid.NewGuid().ToString("N"),
                CreatedAt = DateTime.UtcNow,
                PaidAt = DateTime.UtcNow,
                Booking = booking
            });

            if (booking.PointsUsed > 0)
                await _loyaltyRepository.RedeemAsync(userId.Value, booking.Id, booking.PointsUsed);

            await _loyaltyRepository.EarnAsync(userId.Value, booking.Id, flight.Route!.DistanceKm,
                checkoutVM.Cabin, vm.Passengers.Count,
                $"{flight.Route.Origin!.Code} -> {flight.Route.Destination!.Code} ({booking.Pnr})");

            await _store.CommitAsync();

            TempData["Successful_Notification"] = $"Booking {booking.Pnr} confirmed.";
            return RedirectToAction(nameof(TicketsController.BoardingPass), "Tickets",
                new { area = "Customer", pnr = booking.Pnr });
        }

        private async Task<CheckoutVM?> BuildCheckoutAsync(Flight flight, CabinClass cabin, List<long> seatIds, CheckoutVM? posted)
        {
            var config = FareCalculator.LoadConfig(_store, User.GetUserId());
            if (config is null) return null;

            var (totalSeats, takenSeats) = await _flightRepository.SeatCountsAsync(flight.Id);
            var account = await _loyaltyRepository.GetWithTierAsync(User.GetUserId() ?? Guid.Empty);
            var balance = account?.PointsBalance ?? 0;

            var fare = FareCalculator.Calculate(config, cabin, flight.Route!.DistanceKm,
                AirportTime.LocalDate(flight.DepartureUtc), flight.RouteId, totalSeats, takenSeats,
                Enumerable.Repeat(PassengerType.Adult, Math.Max(seatIds.Count, 1)).ToList(),
                posted?.PointsToUse ?? 0, balance);

            var seats = _store.FlightSeats.Where(s => seatIds.Contains(s.Id)).ToList();
            var labels = seats.Select(s => s.Seat?.SeatNumber ?? s.Id.ToString()).ToList();

            var vm = new CheckoutVM
            {
                FlightId = flight.Id,
                Cabin = cabin,
                SeatIds = seatIds,
                SeatLabels = labels,
                FlightNumber = flight.FlightNumber,
                OriginCode = flight.Route.Origin!.Code,
                DestinationCode = flight.Route.Destination!.Code,
                DepartureUtc = flight.DepartureUtc,
                ArrivalUtc = flight.ArrivalUtc,
                ContactEmail = posted?.ContactEmail ?? User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                ContactPhone = posted?.ContactPhone ?? string.Empty,
                PointsToUse = posted?.PointsToUse ?? 0,
                PaymentMethod = posted?.PaymentMethod ?? PaymentMethod.Card,
                FareTotal = fare.FareTotal,
                TaxTotal = fare.TaxTotal,
                PointsDiscount = fare.PointsDiscount,
                Total = fare.Total,
                PointsEarned = fare.PointsEarned,
                PointsBalance = balance,
                MaxRedeemablePoints = Math.Min(balance, fare.MaxRedeemablePoints),
                Lines = fare.Lines,
                Passengers = posted?.Passengers ?? new List<PassengerInputVM>()
            };

            if (vm.Passengers.Count != seatIds.Count)
            {
                vm.Passengers = Enumerable.Range(0, seatIds.Count)
                    .Select(_ => new PassengerInputVM { DateOfBirth = new DateOnly(1990, 1, 1) })
                    .ToList();
            }

            return vm;
        }
    }
}
