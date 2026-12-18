using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class FlightsController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IFlightRepository _flightRepository;

        public FlightsController(INileWingsStore store, IFlightRepository flightRepository)
        {
            _store = store;
            _flightRepository = flightRepository;
        }

        public async Task<IActionResult> Search(SearchVM search)
        {
            var route = _store.Routes.FirstOrDefault(r =>
                r.Origin!.Code == search.From.ToUpper() && r.Destination!.Code == search.To.ToUpper());

            if (route is null)
            {
                TempData["Error_Notification"] = "There is no route between those two airports yet.";
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "Customer" });
            }

            var config = FareCalculator.LoadConfig(_store, User.GetUserId());
            var flights = (await _flightRepository.SearchAsync(search.From, search.To, search.Date)).ToList();

            var vm = new FlightSearchVM
            {
                Search = search,
                OriginCode = route.Origin!.Code,
                DestinationCode = route.Destination!.Code,
                OriginCity = route.Origin.City,
                DestinationCity = route.Destination.City,
                DistanceKm = route.DistanceKm,
                PricingReady = config is not null
            };

            foreach (var flight in flights)
            {
                var (total, taken) = await _flightRepository.SeatCountsAsync(flight.Id);
                var day = AirportTime.LocalDate(flight.DepartureUtc);

                var economy = config is null ? null : FareCalculator.Calculate(config, CabinClass.Economy, route.DistanceKm, day,
                    route.Id, total, taken, new List<PassengerType> { PassengerType.Adult });
                var business = config is null ? null : FareCalculator.Calculate(config, CabinClass.Business, route.DistanceKm, day,
                    route.Id, total, taken, new List<PassengerType> { PassengerType.Adult });

                vm.Flights.Add(new FlightRowVM
                {
                    FlightId = flight.Id,
                    FlightNumber = flight.FlightNumber,
                    DepartureUtc = flight.DepartureUtc,
                    ArrivalUtc = flight.ArrivalUtc,
                    DurationMin = (int)Math.Round((flight.ArrivalUtc - flight.DepartureUtc).TotalMinutes),
                    AircraftModel = flight.Aircraft?.Model ?? "-",
                    Status = flight.Status.ToString(),
                    SeatsAvailable = total - taken,
                    TotalSeats = total,
                    EconomyPrice = economy?.Total ?? 0m,
                    BusinessPrice = business?.Total ?? 0m,
                    EconomyPoints = economy?.PointsEarned ?? 0,
                    BusinessPoints = business?.PointsEarned ?? 0
                });
            }

            // Five-day fare strip, cheapest fare per day for the searched cabin.
            for (var i = 0; i < 5; i++)
            {
                var day = search.Date.AddDays(i);
                var (dayStart, dayEnd) = AirportTime.DayRangeUtc(day);
                var dayFlights = (await _flightRepository.GetForRouteAsync(route.Id, dayStart, dayEnd)).ToList();
                var prices = new List<decimal>();

                foreach (var flight in dayFlights)
                {
                    if (config is null) continue;
                    var (total, taken) = await _flightRepository.SeatCountsAsync(flight.Id);
                    prices.Add(FareCalculator.Calculate(config, search.Cabin, route.DistanceKm, day, route.Id, total, taken,
                        new List<PassengerType> { PassengerType.Adult }).Total);
                }

                vm.FareStrip.Add(new PriceDayVM
                {
                    Date = day,
                    FlightCount = dayFlights.Count,
                    FromPrice = prices.Count > 0 ? prices.Min() : 0m,
                    Selected = day == search.Date
                });
            }

            return View(vm);
        }
    }
}
