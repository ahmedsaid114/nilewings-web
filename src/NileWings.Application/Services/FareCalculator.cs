using NileWings.Application.Dtos;
using NileWings.Domain.Entities;
using NileWings.Domain.Enums;
using NileWings.Domain.Rules;

namespace NileWings.Application.Services;

/// <summary>Everything the fare formula needs, loaded once and reused for many flights.</summary>
public sealed class PricingConfig
{
    public required IReadOnlyDictionary<CabinClass, PricingRule> Rules { get; init; }
    public required IReadOnlyList<SeasonalMultiplier> Seasons { get; init; }
    public required IReadOnlyList<DemandTier> DemandTiers { get; init; }
    public required IReadOnlyDictionary<PassengerType, decimal> PassengerFactors { get; init; }
    public required IReadOnlyList<TaxRule> Taxes { get; init; }
    public decimal TierMultiplier { get; init; } = 1m;

    public PricingRule RuleFor(CabinClass cabin) => Rules[cabin];

    public decimal SeasonFor(DateOnly day, int routeId) =>
        Seasons.Where(s => s.StartDate <= day && s.EndDate >= day && (s.RouteId is null || s.RouteId == routeId))
               .Select(s => s.Multiplier)
               .DefaultIfEmpty(1m)
               .Max();

    public decimal DemandFor(decimal occupancyPercent) =>
        FareMath.DemandMultiplier(occupancyPercent, DemandTiers.Select(d => (d.MinOccupancyPct, d.MaxOccupancyPct, d.Multiplier)));
}

public sealed record FareResult(
    decimal DistanceKm, decimal FarePerAdult, decimal FareTotal, decimal TaxTotal, decimal PointsDiscount,
    decimal Total, int PointsEarned, decimal SeasonMultiplier, decimal DemandMultiplier, decimal OccupancyPercent,
    int MaxRedeemablePoints, IReadOnlyList<QuoteLineDto> Lines);

/// <summary>
/// The single place a price is produced. Pure function: same inputs, same output, no clock, no I/O.
/// The client never sends a price; every amount is recomputed here on the server.
/// </summary>
public static class FareCalculator
{
    public static FareResult Calculate(
        PricingConfig config,
        CabinClass cabin,
        decimal distanceKm,
        DateOnly departureDate,
        int routeId,
        int totalSeats,
        int takenSeats,
        IReadOnlyList<PassengerType> passengers,
        int pointsToUse = 0,
        int pointsBalance = 0)
    {
        if (passengers.Count == 0)
            throw new ArgumentException("A quote needs at least one passenger.", nameof(passengers));

        var rule = config.RuleFor(cabin);
        var season = config.SeasonFor(departureDate, routeId);
        var occupancy = FareMath.OccupancyPercent(totalSeats, takenSeats);
        var demand = config.DemandFor(occupancy);

        var distancePart = rule.BaseFee + distanceKm * rule.RatePerKm;
        var minApplied = distancePart < rule.MinFare;
        if (minApplied) distancePart = rule.MinFare;

        var factors = passengers.Sum(p => config.PassengerFactors.TryGetValue(p, out var f) ? f : 1m);

        // Decompose so the lines on screen add up exactly to the fare the formula produces.
        var baseLine = (distancePart - distanceKm * rule.RatePerKm) * factors;
        var distanceLine = distanceKm * rule.RatePerKm * factors;
        var seasonLine = (baseLine + distanceLine) * (season - 1m);
        var demandLine = (baseLine + distanceLine + seasonLine) * (demand - 1m);

        var fareTotal = Math.Round(baseLine + distanceLine + seasonLine + demandLine, 2);
        var perAdult = Math.Round(fareTotal / factors, 2);

        var taxTotal = 0m;
        var lines = new List<QuoteLineDto>
        {
            new("base", "Base fare", "الرسم الأساسي", Math.Round(baseLine, 2)),
            new("distance", $"Distance fare ({distanceKm:0.##} km x {rule.RatePerKm:0.00})",
                $"سعر المسافة ({distanceKm:0.##} كم x {rule.RatePerKm:0.00})", Math.Round(distanceLine, 2))
        };
        if (Math.Abs(season) > 0.0001m && season != 1m)
            lines.Add(new("season", $"Season x {season:0.00}", $"الموسم x {season:0.00}", Math.Round(seasonLine, 2)));
        if (demand != 1m)
            lines.Add(new("demand", $"Demand x {demand:0.00}", $"الطلب x {demand:0.00}", Math.Round(demandLine, 2)));
        if (minApplied)
            lines.Add(new("min", "Minimum fare applied", "تم تطبيق الحد الأدنى", 0m));

        foreach (var tax in config.Taxes)
        {
            var amount = tax.Type == TaxType.Percent
                ? Math.Round(fareTotal * tax.Value / 100m, 2)
                : Math.Round(tax.Value * (tax.AppliesPerTicket ? passengers.Count : 1), 2);
            taxTotal += amount;
            var label = tax.Type == TaxType.Percent ? $"{tax.Name} {tax.Value:0.##}%" : $"{tax.Name}";
            lines.Add(new("tax:" + tax.Id, label, label, amount));
        }

        var maxRedeemable = LoyaltyRules.PointsForDiscount(Math.Round(fareTotal * LoyaltyRules.MaxDiscountShare, 2));
        var usable = Math.Min(pointsToUse, Math.Max(pointsBalance, 0));
        var discount = LoyaltyRules.DiscountFor(usable, fareTotal);
        var pointsActuallyUsed = discount == 0m ? 0 : LoyaltyRules.PointsForDiscount(discount);
        if (discount > 0m)
            lines.Add(new("points", $"Points discount ({pointsActuallyUsed} pts)", $"خصم النقاط ({pointsActuallyUsed} نقطة)", -discount));

        var earnPerPassenger = LoyaltyRules.CalcEarn(distanceKm, cabin, config.TierMultiplier);
        var earn = earnPerPassenger * passengers.Count(p => p != PassengerType.Infant);

        return new FareResult(
            distanceKm, perAdult, fareTotal, Math.Round(taxTotal, 2), discount,
            Math.Round(fareTotal + taxTotal - discount, 2), earn, season, demand, occupancy, maxRedeemable, lines);
    }
}
