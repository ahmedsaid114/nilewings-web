using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Enums;

namespace NileWings.Application.Services;

public interface IFlightSearchService
{
    Task<IReadOnlyList<AirportDto>> AirportsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<PopularRouteDto>> PopularRoutesAsync(CancellationToken ct = default);
    Task<FlightSearchResult> SearchAsync(string from, string to, DateOnly date, CabinClass cabin, int passengers, CancellationToken ct = default);
    Task<IReadOnlyList<PriceCalendarDay>> PriceCalendarAsync(string from, string to, CabinClass cabin, DateOnly start, int days, CancellationToken ct = default);
    Task<FlightDetailDto> DetailAsync(int flightId, CancellationToken ct = default);
}

public sealed class FlightSearchService(INileWingsStore store, IPricingService pricing, IClock clock) : IFlightSearchService
{
    private static readonly (string From, string To)[] PopularPairs =
    [
        ("CAI", "SSH"), ("CAI", "LXR"), ("CAI", "ASW"), ("HRG", "CAI"),
        ("CAI", "HRG"), ("CAI", "HBE"), ("LXR", "ASW"), ("SSH", "HRG")
    ];

    public async Task<IReadOnlyList<AirportDto>> AirportsAsync(CancellationToken ct = default) =>
        await store.Airports
            .Where(a => a.IsActive)
            .OrderBy(a => a.Code)
            .Select(a => new AirportDto(a.Id, a.Code, a.Name, a.City, a.CityAr))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<PopularRouteDto>> PopularRoutesAsync(CancellationToken ct = default)
    {
        var config = await pricing.LoadConfigAsync(null, ct);
        var routes = await store.Routes
            .Where(r => r.IsActive)
            .ToListAsync(ct);

        var today = clock.TodayUtc;
        var horizon = today.AddDays(14);
        var (startUtc, _) = AirportTime.DayRangeUtc(today);
        var (_, endUtc) = AirportTime.DayRangeUtc(horizon);
        var flights = await store.Flights
            .Where(f => f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc)
            .Select(f => new { f.Id, f.RouteId, f.DepartureUtc })
            .ToListAsync(ct);

        var counts = await SeatCountsByFlightAsync(flights.Select(f => f.Id).ToList(), ct);

        var result = new List<PopularRouteDto>();
        foreach (var pair in PopularPairs)
        {
            var route = routes.FirstOrDefault(r => r.Origin.Code == pair.From && r.Destination.Code == pair.To);
            if (route is null) continue;

            var prices = flights.Where(f => f.RouteId == route.Id)
                .Select(f =>
                {
                    var (total, taken) = counts.GetValueOrDefault(f.Id);
                    return FareCalculator.Calculate(config, CabinClass.Economy, route.DistanceKm,
                        AirportTime.LocalDate(f.DepartureUtc), route.Id, total, taken, [PassengerType.Adult]).Total;
                })
                .ToList();

            result.Add(new PopularRouteDto(route.Origin.Code, route.Destination.Code, route.Origin.City,
                route.Destination.City, route.Origin.CityAr, route.Destination.CityAr,
                route.DistanceKm, prices.Count == 0 ? 0m : prices.Min(), route.EstimatedDurationMin));
        }
        return result;
    }

    public async Task<FlightSearchResult> SearchAsync(string from, string to, DateOnly date, CabinClass cabin, int passengers, CancellationToken ct = default)
    {
        passengers = Math.Clamp(passengers, 1, 9);
        var route = await store.Routes
            .FirstOrDefaultAsync(r => r.Origin.Code == from.ToUpper() && r.Destination.Code == to.ToUpper(), ct)
            ?? throw DomainException.NotFound("Route");

        var (startUtc, endUtc) = AirportTime.DayRangeUtc(date);
        var flights = await store.Flights
            .Where(f => f.RouteId == route.Id && f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc
                        && f.Status != FlightStatus.Cancelled)
            .OrderBy(f => f.DepartureUtc)
            .ToListAsync(ct);

        var config = await pricing.LoadConfigAsync(null, ct);
        var counts = await SeatCountsByFlightAsync(flights.Select(f => f.Id).ToList(), ct);
        var party = Enumerable.Repeat(PassengerType.Adult, passengers).ToList();

        var cards = new List<FlightCardDto>();
        foreach (var f in flights)
        {
            var (total, taken) = counts.GetValueOrDefault(f.Id);
            var fare = FareCalculator.Calculate(config, cabin, route.DistanceKm, AirportTime.LocalDate(f.DepartureUtc),
                route.Id, total, taken, party);

            cards.Add(new FlightCardDto(f.Id, f.FlightNumber, f.DepartureUtc, f.ArrivalUtc,
                (int)Math.Round((f.ArrivalUtc - f.DepartureUtc).TotalMinutes), route.DistanceKm, cabin,
                fare.FarePerAdult, fare.Total, fare.PointsEarned, f.Aircraft.Model,
                total - taken, total, f.Status.ToString()));
        }

        return new FlightSearchResult(route.Origin.Code, route.Destination.Code, route.Origin.City,
            route.Destination.City, date, route.DistanceKm, passengers, cabin, cards);
    }

    public async Task<IReadOnlyList<PriceCalendarDay>> PriceCalendarAsync(string from, string to, CabinClass cabin, DateOnly start, int days, CancellationToken ct = default)
    {
        days = Math.Clamp(days, 1, 31);
        var route = await store.Routes
            .FirstOrDefaultAsync(r => r.Origin.Code == from.ToUpper() && r.Destination.Code == to.ToUpper(), ct)
            ?? throw DomainException.NotFound("Route");

        var (startUtc, _) = AirportTime.DayRangeUtc(start);
        var (_, endUtc) = AirportTime.DayRangeUtc(start.AddDays(days));

        var flights = await store.Flights
            .Where(f => f.RouteId == route.Id && f.DepartureUtc >= startUtc && f.DepartureUtc < endUtc
                        && f.Status != FlightStatus.Cancelled)
            .Select(f => new { f.Id, f.DepartureUtc })
            .ToListAsync(ct);

        var config = await pricing.LoadConfigAsync(null, ct);
        var counts = await SeatCountsByFlightAsync(flights.Select(f => f.Id).ToList(), ct);

        var result = new List<PriceCalendarDay>();
        for (var i = 0; i < days; i++)
        {
            var day = start.AddDays(i);
            var (dayStart, dayEnd) = AirportTime.DayRangeUtc(day);
            var todays = flights.Where(f => f.DepartureUtc >= dayStart && f.DepartureUtc < dayEnd).ToList();

            var prices = todays.Select(f =>
            {
                var (total, taken) = counts.GetValueOrDefault(f.Id);
                return FareCalculator.Calculate(config, cabin, route.DistanceKm, day, route.Id, total, taken,
                    [PassengerType.Adult]).Total;
            }).ToList();

            result.Add(new PriceCalendarDay(day, prices.Count == 0 ? 0m : prices.Min(), todays.Count));
        }
        return result;
    }

    public async Task<FlightDetailDto> DetailAsync(int flightId, CancellationToken ct = default)
    {
        var f = await store.Flights
            
            
            .FirstOrDefaultAsync(x => x.Id == flightId, ct)
            ?? throw DomainException.NotFound("Flight");

        var counts = await SeatCountsByFlightAsync([f.Id], ct);
        var (total, taken) = counts.GetValueOrDefault(f.Id);

        return new FlightDetailDto(f.Id, f.FlightNumber,
            new AirportDto(f.Route.Origin.Id, f.Route.Origin.Code, f.Route.Origin.Name, f.Route.Origin.City, f.Route.Origin.CityAr),
            new AirportDto(f.Route.Destination.Id, f.Route.Destination.Code, f.Route.Destination.Name, f.Route.Destination.City, f.Route.Destination.CityAr),
            f.DepartureUtc, f.ArrivalUtc, (int)Math.Round((f.ArrivalUtc - f.DepartureUtc).TotalMinutes),
            f.Route.DistanceKm, f.Aircraft.Model, f.Gate, f.Status.ToString(), total - taken, total);
    }

    private async Task<Dictionary<int, (int Total, int Taken)>> SeatCountsByFlightAsync(List<int> flightIds, CancellationToken ct)
    {
        if (flightIds.Count == 0) return [];

        var rows = await store.FlightSeats
            .Where(s => flightIds.Contains(s.FlightId))
            .GroupBy(s => s.FlightId)
            .Select(g => new
            {
                FlightId = g.Key,
                Total = g.Count(),
                Taken = g.Count(x => x.Status != SeatStatus.Available)
            })
            .ToListAsync(ct);

        return rows.ToDictionary(r => r.FlightId, r => (r.Total, r.Taken));
    }
}

/// <summary>All NileWings airports are in Egypt; this keeps local-date math in one place.</summary>
public static class AirportTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(2);

    public static (DateTime StartUtc, DateTime EndUtc) DayRangeUtc(DateOnly day)
    {
        var start = day.ToDateTime(TimeOnly.MinValue) - Offset;
        return (DateTime.SpecifyKind(start, DateTimeKind.Utc), DateTime.SpecifyKind(start.AddDays(1), DateTimeKind.Utc));
    }

    public static DateTime ToLocal(DateTime utc) => DateTime.SpecifyKind(utc + Offset, DateTimeKind.Unspecified);
    public static DateOnly LocalDate(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc));
}
