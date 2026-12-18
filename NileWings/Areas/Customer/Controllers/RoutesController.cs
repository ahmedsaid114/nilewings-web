using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class RoutesController : Controller
    {
        private static readonly (string From, string To)[] PopularPairs =
        {
            ("CAI", "SSH"), ("CAI", "LXR"), ("CAI", "ASW"), ("HRG", "CAI"),
            ("CAI", "HRG"), ("CAI", "HBE"), ("LXR", "ASW"), ("SSH", "HRG")
        };

        private readonly INileWingsStore _store;

        public RoutesController(INileWingsStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            var config = FareCalculator.LoadConfig(_store);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var vm = new PopularRoutesVM();

            foreach (var pair in PopularPairs)
            {
                var route = _store.Routes.FirstOrDefault(r =>
                    r.Origin!.Code == pair.From && r.Destination!.Code == pair.To);
                if (route is null) continue;

                var fromPrice = 0m;
                if (config is not null)
                {
                    var (startUtc, endUtc) = AirportTime.DayRangeUtc(today);
                    var prices = _store.Flights
                        .Where(f => f.RouteId == route.Id && f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc.AddDays(14))
                        .ToList()
                        .Select(f => FareCalculator.Calculate(config, CabinClass.Economy, route.DistanceKm,
                            AirportTime.LocalDate(f.DepartureUtc), route.Id, 100, 0,
                            new List<PassengerType> { PassengerType.Adult }).Total)
                        .ToList();
                    if (prices.Count > 0) fromPrice = prices.Min();
                }

                vm.Routes.Add(new PopularRouteRowVM
                {
                    OriginCode = route.Origin!.Code,
                    DestinationCode = route.Destination!.Code,
                    OriginCity = route.Origin.City,
                    DestinationCity = route.Destination.City,
                    DistanceKm = route.DistanceKm,
                    DurationMin = route.EstimatedDurationMin,
                    FromPrice = fromPrice
                });
            }

            return View(vm);
        }
    }
}
