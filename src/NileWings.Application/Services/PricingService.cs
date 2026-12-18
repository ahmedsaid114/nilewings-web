using NileWings.Application.Data;
using NileWings.Application.Abstractions;
using NileWings.Application.Dtos;
using NileWings.Domain.Common;
using NileWings.Domain.Enums;

namespace NileWings.Application.Services;

public interface IPricingService
{
    Task<QuoteDto> QuoteAsync(QuoteRequest request, Guid? userId, CancellationToken ct = default);
    Task<PricingConfig> LoadConfigAsync(Guid? userId, CancellationToken ct = default);
    Task<QuoteDto> SimulateAsync(int routeId, CabinClass cabin, decimal occupancyPercent, DateOnly date, int pointsToUse, CancellationToken ct = default);
    Task<(int Total, int Taken)> SeatCountsAsync(int flightId, CancellationToken ct = default);
}

public sealed class PricingService(INileWingsStore store) : IPricingService
{
    public async Task<PricingConfig> LoadConfigAsync(Guid? userId, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var rules = await store.PricingRules
            .Where(r => r.IsActive && (r.EffectiveTo == null || r.EffectiveTo >= today))
            .OrderByDescending(r => r.EffectiveFrom)
            .ToListAsync(ct);

        var byCabin = rules.GroupBy(r => r.CabinClass).ToDictionary(g => g.Key, g => g.First());
        if (!byCabin.ContainsKey(CabinClass.Economy) || !byCabin.ContainsKey(CabinClass.Business))
            throw new DomainException("Pricing rules are not configured for both cabins.", 500);

        var seasons = await store.SeasonalMultipliers.Where(s => s.IsActive).ToListAsync(ct);
        var demand = await store.DemandTiers.ToListAsync(ct);
        var factors = await store.PassengerDiscounts
            .ToDictionaryAsync(p => p.PassengerType, p => p.FareFactor, ct);
        var taxes = await store.TaxRules.Where(t => t.IsActive).ToListAsync(ct);

        var tierMultiplier = 1m;
        if (userId is not null)
        {
            var account = await store.LoyaltyAccounts
                .FirstOrDefaultAsync(a => a.UserId == userId, ct);
            if (account is not null) tierMultiplier = account.Tier.EarnMultiplier;
        }

        return new PricingConfig
        {
            Rules = byCabin,
            Seasons = seasons,
            DemandTiers = demand,
            PassengerFactors = factors,
            Taxes = taxes,
            TierMultiplier = tierMultiplier
        };
    }

    public async Task<QuoteDto> QuoteAsync(QuoteRequest request, Guid? userId, CancellationToken ct = default)
    {
        var flight = await store.Flights
            .FirstOrDefaultAsync(f => f.Id == request.FlightId, ct)
            ?? throw DomainException.NotFound("Flight");

        var config = await LoadConfigAsync(userId, ct);
        var (total, taken) = await SeatCountsAsync(flight.Id, ct);

        var balance = 0;
        if (userId is not null)
            balance = await store.LoyaltyAccounts
                .Where(a => a.UserId == userId).Select(a => a.PointsBalance).FirstOrDefaultAsync(ct);

        var fare = FareCalculator.Calculate(
            config, request.Cabin, flight.Route.DistanceKm,
            DateOnly.FromDateTime(flight.DepartureUtc), flight.RouteId, total, taken,
            request.Passengers, request.PointsToUse, balance);

        return new QuoteDto(
            flight.Id, fare.DistanceKm, fare.FarePerAdult, fare.FareTotal, fare.TaxTotal, fare.PointsDiscount,
            fare.Total, fare.PointsEarned, fare.SeasonMultiplier, fare.DemandMultiplier, fare.OccupancyPercent,
            fare.MaxRedeemablePoints, balance, fare.Lines);
    }

    /// <summary>Admin price simulator: prices any route/cabin/occupancy without touching a real flight.</summary>
    public async Task<QuoteDto> SimulateAsync(int routeId, CabinClass cabin, decimal occupancyPercent, DateOnly date, int pointsToUse, CancellationToken ct = default)
    {
        var route = await store.Routes.FirstOrDefaultAsync(r => r.Id == routeId, ct)
                    ?? throw DomainException.NotFound("Route");

        var config = await LoadConfigAsync(null, ct);
        const int totalSeats = 100;
        var taken = (int)Math.Round(occupancyPercent);

        var fare = FareCalculator.Calculate(config, cabin, route.DistanceKm, date, routeId, totalSeats, taken,
            [PassengerType.Adult], pointsToUse, 0);

        return new QuoteDto(0, fare.DistanceKm, fare.FarePerAdult, fare.FareTotal, fare.TaxTotal, fare.PointsDiscount,
            fare.Total, fare.PointsEarned, fare.SeasonMultiplier, fare.DemandMultiplier, fare.OccupancyPercent,
            fare.MaxRedeemablePoints, 0, fare.Lines);
    }

    public async Task<(int Total, int Taken)> SeatCountsAsync(int flightId, CancellationToken ct)
    {
        var total = await store.FlightSeats.CountAsync(s => s.FlightId == flightId, ct);
        var taken = await store.FlightSeats.CountAsync(s => s.FlightId == flightId && s.Status != SeatStatus.Available, ct);
        return (total, taken);
    }
}
