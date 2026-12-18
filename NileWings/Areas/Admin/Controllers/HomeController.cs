using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Agent")]
    public class HomeController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IFlightRepository _flightRepository;

        public HomeController(INileWingsStore store, IFlightRepository flightRepository)
        {
            _store = store;
            _flightRepository = flightRepository;
        }

        public async Task<IActionResult> Index(int? routeId, decimal? occupancy, CabinClass? cabin)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var (todayStart, todayEnd) = AirportTime.DayRangeUtc(today);
            var (yStart, yEnd) = AirportTime.DayRangeUtc(today.AddDays(-1));

            var bookings = _store.Bookings
                .Where(b => b.CreatedAt >= todayStart.AddDays(-8))
                .ToList();

            var todayBookings = bookings.Where(b => b.CreatedAt >= todayStart && b.CreatedAt < todayEnd
                                                    && b.Status != BookingStatus.Cancelled).ToList();
            var yesterdayBookings = bookings.Where(b => b.CreatedAt >= yStart && b.CreatedAt < yEnd
                                                        && b.Status != BookingStatus.Cancelled).ToList();

            var revenueToday = todayBookings.Sum(b => b.TotalAmount);
            var revenueYesterday = yesterdayBookings.Sum(b => b.TotalAmount);

            var seatRows = _store.FlightSeats
                .Where(s => s.Flight!.DepartureUtc >= todayStart && s.Flight.DepartureUtc < todayStart.AddDays(7))
                .ToList();
            var loadFactor = seatRows.Count == 0
                ? 0m
                : Math.Round(seatRows.Count(s => s.Status != SeatStatus.Available) * 100m / seatRows.Count, 1);

            var pointsToday = _store.PointTransactions
                .Where(t => t.Type == PointTxnType.Earn && t.CreatedAt >= todayStart && t.CreatedAt < todayEnd)
                .Sum(t => t.Points);

            var businessShare = todayBookings.Count == 0
                ? 0m
                : Math.Round(todayBookings.Count(b => b.CabinClass == CabinClass.Business) * 100m / todayBookings.Count, 1);

            var vm = new DashboardVM
            {
                Kpis = new List<KpiVM>
                {
                    new() { Label = "Bookings Today", Value = todayBookings.Count.ToString(), Note = Delta(todayBookings.Count, yesterdayBookings.Count) },
                    new() { Label = "Revenue Today", Value = $"{revenueToday:N0}", Unit = "EGP", Note = Delta(revenueToday, revenueYesterday), ValueClass = "text-navy" },
                    new() { Label = "7-Day Load Factor", Value = $"{loadFactor:0.0}", Unit = "%" },
                    new() { Label = "Points Issued Today", Value = $"{pointsToday:N0}", Unit = "PTS", NoteClass = "text-terracotta" },
                    new() { Label = "Business Cabin Share", Value = $"{businessShare:0.0}", Unit = "%" }
                }
            };

            // Route analytics over the last 7 days.
            foreach (var group in bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.Flight?.Route is not null)
                .GroupBy(b => $"{b.Flight!.Route!.Origin!.Code} -> {b.Flight.Route.Destination!.Code}"))
            {
                var sold = group.Sum(b => b.Passengers.Count);
                var capacity = group.Select(b => b.FlightId).Distinct()
                    .Sum(flightId => _store.FlightSeats.Count(s => s.FlightId == flightId));

                vm.Routes.Add(new RouteStatVM
                {
                    Route = group.Key,
                    Passengers = sold,
                    LoadPercent = capacity == 0 ? 0 : Math.Round(sold * 100m / capacity, 1),
                    AverageFare = Math.Round(group.Average(b => b.TotalAmount), 2)
                });
            }

            foreach (var flight in await _flightRepository.GetUpcomingAsync(5))
            {
                var (total, taken) = await _flightRepository.SeatCountsAsync(flight.Id);
                vm.NextDepartures.Add(new NextDepartureVM
                {
                    FlightId = flight.Id,
                    FlightNumber = flight.FlightNumber,
                    Route = $"{flight.Route?.Origin?.Code} -> {flight.Route?.Destination?.Code}",
                    DepartureUtc = flight.DepartureUtc,
                    OccupancyPercent = total == 0 ? 0 : (int)Math.Round(taken * 100.0 / total),
                    Status = flight.Status.ToString(),
                    Gate = flight.Gate
                });
            }

            // Live fare simulator.
            var routes = _store.Routes.OrderBy(r => r.Id).ToList();
            var config = FareCalculator.LoadConfig(_store);
            vm.PricingReady = config is not null;
            vm.RouteId = routeId ?? routes.FirstOrDefault()?.Id ?? 0;
            vm.OccupancyPercent = occupancy ?? 55m;
            vm.Cabin = cabin ?? CabinClass.Economy;

            var route = routes.FirstOrDefault(r => r.Id == vm.RouteId);
            if (config is not null && route is not null)
            {
                var fare = FareCalculator.Calculate(config, vm.Cabin, route.DistanceKm, today, route.Id,
                    100, (int)Math.Round(vm.OccupancyPercent), new List<PassengerType> { PassengerType.Adult });
                vm.BaseFare = FareCalculator.Calculate(config, vm.Cabin, route.DistanceKm, today, route.Id,
                    100, 0, new List<PassengerType> { PassengerType.Adult }).Total;
                vm.SimulatedFare = fare.Total;
            }

            ViewBag.Routes = routes;
            return View(vm);
        }

        private static string Delta(decimal today, decimal yesterday)
        {
            if (yesterday == 0) return today == 0 ? "no change" : "+100%";
            var delta = Math.Round((today - yesterday) / yesterday * 100m, 1);
            return delta >= 0 ? $"+{delta}% vs yesterday" : $"{delta}% vs yesterday";
        }
    }
}
