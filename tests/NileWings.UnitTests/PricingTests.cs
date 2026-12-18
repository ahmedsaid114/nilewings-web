using NileWings.Application.Services;
using NileWings.Domain.Entities;
using NileWings.Domain.Enums;
using NileWings.Domain.Rules;
using Xunit;

namespace NileWings.UnitTests;

public class PricingTests
{
    /// <summary>The reference fare configuration the specification ships with.</summary>
    private static PricingConfig Config(decimal tierMultiplier = 1m) => new()
    {
        Rules = new Dictionary<CabinClass, PricingRule>
        {
            [CabinClass.Economy] = new() { CabinClass = CabinClass.Economy, BaseFee = 250m, RatePerKm = 1.40m, MinFare = 450m },
            [CabinClass.Business] = new() { CabinClass = CabinClass.Business, BaseFee = 600m, RatePerKm = 2.60m, MinFare = 1200m }
        },
        Seasons = [],
        DemandTiers =
        [
            new() { MinOccupancyPct = 0, MaxOccupancyPct = 49, Multiplier = 1.00m },
            new() { MinOccupancyPct = 50, MaxOccupancyPct = 70, Multiplier = 1.10m },
            new() { MinOccupancyPct = 71, MaxOccupancyPct = 90, Multiplier = 1.25m },
            new() { MinOccupancyPct = 91, MaxOccupancyPct = 100, Multiplier = 1.50m }
        ],
        PassengerFactors = new Dictionary<PassengerType, decimal>
        {
            [PassengerType.Adult] = 1.00m, [PassengerType.Child] = 0.75m, [PassengerType.Infant] = 0.10m
        },
        Taxes =
        [
            new() { Id = 1, Name = "VAT", Type = TaxType.Percent, Value = 14m },
            new() { Id = 2, Name = "Airport fee", Type = TaxType.Fixed, Value = 60m }
        ],
        TierMultiplier = tierMultiplier
    };

    [Fact]
    public void Spec_worked_example_CAI_ASW_economy_55_percent_occupancy()
    {
        // Section 5.3: distance 699 km, occupancy 55% (demand x1.10), 800 points redeemed.
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m,
            new DateOnly(2027, 1, 12), 1, 100, 55, [PassengerType.Adult], pointsToUse: 800, pointsBalance: 5000);

        Assert.Equal(1351.46m, fare.FareTotal);          // (250 + 699 x 1.40) x 1.10
        Assert.Equal(249.20m, fare.TaxTotal);            // 14% VAT (189.20) + 60 airport fee
        Assert.Equal(80.00m, fare.PointsDiscount);       // 800 points x 0.10
        Assert.Equal(1520.66m, fare.Total);              // exactly the number in the spec
        Assert.Equal(1.10m, fare.DemandMultiplier);
    }

    [Fact]
    public void Quote_lines_add_up_to_the_fare()
    {
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 698.84m,
            new DateOnly(2027, 1, 12), 1, 100, 75, [PassengerType.Adult]);

        var fareLines = fare.Lines
            .Where(l => !l.Code.StartsWith("tax:") && l.Code != "points")
            .Sum(l => l.Amount);
        var taxLines = fare.Lines.Where(l => l.Code.StartsWith("tax:")).Sum(l => l.Amount);

        Assert.Equal(fare.FareTotal, fareLines);
        Assert.Equal(fare.TaxTotal, taxLines);
        Assert.Equal(fare.FareTotal + fare.TaxTotal, fare.Total);
    }

    [Fact]
    public void Demand_tiers_follow_occupancy()
    {
        Assert.Equal(1.00m, FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Adult]).DemandMultiplier);
        Assert.Equal(1.10m, FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 55, [PassengerType.Adult]).DemandMultiplier);
        Assert.Equal(1.25m, FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 75, [PassengerType.Adult]).DemandMultiplier);
        Assert.Equal(1.50m, FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 95, [PassengerType.Adult]).DemandMultiplier);
    }

    [Fact]
    public void Minimum_fare_wins_on_very_short_routes()
    {
        // 20 km x 1.40 + 250 = 278, below the 450 minimum.
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 20m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Adult]);
        Assert.Equal(450m, fare.FareTotal);
    }

    [Fact]
    public void Children_and_infants_get_their_fare_factors()
    {
        var adult = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Adult]);
        var child = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Child]);
        var infant = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Infant]);

        Assert.Equal(1228.60m, adult.FareTotal);
        Assert.Equal(921.45m, child.FareTotal);   // x0.75
        Assert.Equal(122.86m, infant.FareTotal);  // x0.10
    }

    [Fact]
    public void Infants_earn_no_points()
    {
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0,
            [PassengerType.Adult, PassengerType.Infant]);
        Assert.Equal(349, fare.PointsEarned);
    }

    [Fact]
    public void Business_cabin_costs_more_and_earns_more()
    {
        var economy = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Adult]);
        var business = FareCalculator.Calculate(Config(), CabinClass.Business, 699m, DateOnly.MinValue, 1, 100, 0, [PassengerType.Adult]);

        Assert.True(business.FareTotal > economy.FareTotal);
        Assert.Equal(524, business.PointsEarned);   // floor(699 x 0.5 x 1.5 x 1.00)
    }

    [Fact]
    public void Points_discount_is_capped_at_thirty_percent_of_the_fare()
    {
        // 10,000 points would be 1,000 EGP, but the cap on a 1,228.60 fare is 368.58.
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0,
            [PassengerType.Adult], pointsToUse: 10_000, pointsBalance: 10_000);

        Assert.Equal(368.58m, fare.PointsDiscount);
        Assert.Equal(3_686, fare.MaxRedeemablePoints);
    }

    [Fact]
    public void Fewer_than_one_hundred_points_buys_nothing()
    {
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0,
            [PassengerType.Adult], pointsToUse: 99, pointsBalance: 5000);
        Assert.Equal(0m, fare.PointsDiscount);
    }

    [Fact]
    public void You_cannot_redeem_more_points_than_you_hold()
    {
        var fare = FareCalculator.Calculate(Config(), CabinClass.Economy, 699m, DateOnly.MinValue, 1, 100, 0,
            [PassengerType.Adult], pointsToUse: 5000, pointsBalance: 300);
        Assert.Equal(30m, fare.PointsDiscount);
    }
}
