using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly INileWingsStore _store;

        public HomeController(INileWingsStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            var airports = _store.Airports.Where(a => a.IsActive).OrderBy(a => a.Code).ToList();
            var config = FareCalculator.LoadConfig(_store);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var (startUtc, endUtc) = AirportTime.DayRangeUtc(today);

            var vm = new HomeVM
            {
                Airports = airports,
                Search = new SearchVM()
            };

            foreach (var airport in airports)
            {
                var fromPrice = 0m;
                if (config is not null)
                {
                    var prices = _store.Routes
                        .Where(r => r.OriginAirportId == airport.Id)
                        .ToList()
                        .Select(r => FareCalculator.Calculate(config, CabinClass.Economy, r.DistanceKm, today, r.Id, 100, 0,
                            new List<PassengerType> { PassengerType.Adult }).Total)
                        .ToList();
                    if (prices.Count > 0) fromPrice = prices.Min();
                }

                vm.Network.Add(new NetworkRowVM
                {
                    Code = airport.Code,
                    AirportName = airport.Name,
                    City = airport.City,
                    DailyDepartures = _store.Flights.Count(f => f.Route!.OriginAirportId == airport.Id
                                                               && f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc),
                    FromPrice = fromPrice
                });
            }

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
