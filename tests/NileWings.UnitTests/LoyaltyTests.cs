using NileWings.Domain.Entities;
using NileWings.Domain.Enums;
using NileWings.Domain.Rules;
using Xunit;

namespace NileWings.UnitTests;

public class LoyaltyTests
{
    private static readonly List<LoyaltyTier> Tiers =
    [
        new() { Id = 1, Name = "Blue", MinLifetimePoints = 0, EarnMultiplier = 1.00m },
        new() { Id = 2, Name = "Silver", MinLifetimePoints = 5000, EarnMultiplier = 1.25m },
        new() { Id = 3, Name = "Gold", MinLifetimePoints = 15000, EarnMultiplier = 1.50m },
        new() { Id = 4, Name = "Platinum", MinLifetimePoints = 30000, EarnMultiplier = 2.00m }
    ];

    [Theory]
    [InlineData(699, 1.00, 349)]   // Blue, economy
    [InlineData(699, 1.25, 436)]   // Silver, economy - the spec's example
    [InlineData(699, 1.50, 524)]   // Gold
    [InlineData(699, 2.00, 699)]   // Platinum
    public void Earn_rate_scales_with_tier(decimal km, double multiplier, int expected)
    {
        Assert.Equal(expected, LoyaltyRules.CalcEarn(km, CabinClass.Economy, (decimal)multiplier));
    }

    [Fact]
    public void Business_earns_fifty_percent_more()
    {
        Assert.Equal(524, LoyaltyRules.CalcEarn(699m, CabinClass.Business, 1.00m));
    }

    [Theory]
    [InlineData(0, "Blue")]
    [InlineData(4999, "Blue")]
    [InlineData(5000, "Silver")]
    [InlineData(14999, "Silver")]
    [InlineData(15000, "Gold")]
    [InlineData(30000, "Platinum")]
    [InlineData(90000, "Platinum")]
    public void Tier_resolves_from_lifetime_points(int lifetime, string expected)
    {
        Assert.Equal(expected, LoyaltyRules.ResolveTier(Tiers, lifetime).Name);
    }

    [Fact]
    public void Redeem_rate_is_ten_piastres_per_point()
    {
        Assert.Equal(100m, LoyaltyRules.DiscountFor(1000, 5000m));
        Assert.Equal(800, LoyaltyRules.PointsForDiscount(80m));
    }

    [Fact]
    public void Redeem_cap_is_thirty_percent_of_the_fare()
    {
        Assert.Equal(300m, LoyaltyRules.DiscountFor(5000, 1000m));
    }
}
