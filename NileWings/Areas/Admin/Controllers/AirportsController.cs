using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Agent")]
    public class AirportsController : Controller
    {
        private readonly INileWingsStore _store;

        public AirportsController(INileWingsStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            return View(new AdminAirportsVM
            {
                Airports = _store.Airports.OrderBy(a => a.Code).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(AirportFormVM form)
        {
            if (string.IsNullOrWhiteSpace(form.Code) || string.IsNullOrWhiteSpace(form.City))
            {
                TempData["Error_Notification"] = "The airport needs a code and a city.";
                return RedirectToAction(nameof(Index));
            }
            if (_store.Airports.Any(a => a.Code == form.Code.ToUpper()))
            {
                TempData["Error_Notification"] = $"Airport {form.Code.ToUpper()} already exists.";
                return RedirectToAction(nameof(Index));
            }

            await _store.AddAsync(new Airport
            {
                Code = form.Code.Trim().ToUpper(),
                Name = string.IsNullOrWhiteSpace(form.Name) ? form.City : form.Name.Trim(),
                City = form.City.Trim(),
                CityAr = form.CityAr ?? string.Empty,
                Latitude = form.Latitude,
                Longitude = form.Longitude,
                Country = "Egypt",
                TimeZoneId = "Africa/Cairo",
                IsActive = form.IsActive
            });
            await _store.CommitAsync();

            TempData["Successful_Notification"] = $"Airport {form.Code.ToUpper()} created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(AirportFormVM form)
        {
            var airport = _store.Airports.FirstOrDefault(a => a.Id == form.Id);
            if (airport is null) return NotFound();

            airport.Code = form.Code.Trim().ToUpper();
            airport.Name = form.Name;
            airport.City = form.City;
            airport.CityAr = form.CityAr ?? string.Empty;
            airport.Latitude = form.Latitude;
            airport.Longitude = form.Longitude;
            airport.IsActive = form.IsActive;
            await _store.CommitAsync();

            TempData["Successful_Notification"] = "Airport updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
