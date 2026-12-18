using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Agent")]
    public class RoutesController : Controller
    {
        private readonly INileWingsStore _store;

        public RoutesController(INileWingsStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            return View(new AdminRoutesVM
            {
                Routes = _store.Routes.OrderBy(r => r.Id).ToList(),
                Airports = _store.Airports.OrderBy(a => a.Code).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(RouteFormVM form)
        {
            if (form.OriginAirportId == form.DestinationAirportId)
            {
                TempData["Error_Notification"] = "Origin and destination must be different airports.";
                return RedirectToAction(nameof(Index));
            }

            var origin = _store.Airports.FirstOrDefault(a => a.Id == form.OriginAirportId);
            var destination = _store.Airports.FirstOrDefault(a => a.Id == form.DestinationAirportId);
            if (origin is null || destination is null)
            {
                TempData["Error_Notification"] = "Pick two airports that exist.";
                return RedirectToAction(nameof(Index));
            }

            var km = GeoMath.HaversineKm(origin.Latitude, origin.Longitude, destination.Latitude, destination.Longitude);
            await _store.AddAsync(new Route
            {
                OriginAirportId = origin.Id,
                DestinationAirportId = destination.Id,
                Origin = origin,
                Destination = destination,
                DistanceKm = km,
                EstimatedDurationMin = form.EstimatedDurationMin > 0 ? form.EstimatedDurationMin : GeoMath.EstimateDurationMin(km),
                IsActive = form.IsActive
            });
            await _store.CommitAsync();

            TempData["Successful_Notification"] = $"Route {origin.Code} -> {destination.Code} created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(RouteFormVM form)
        {
            var route = _store.Routes.FirstOrDefault(r => r.Id == form.Id);
            if (route is null) return NotFound();

            route.OriginAirportId = form.OriginAirportId;
            route.DestinationAirportId = form.DestinationAirportId;
            route.EstimatedDurationMin = form.EstimatedDurationMin;
            route.IsActive = form.IsActive;
            await _store.CommitAsync();

            TempData["Successful_Notification"] = "Route updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
