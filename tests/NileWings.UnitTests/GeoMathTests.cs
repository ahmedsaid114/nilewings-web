using NileWings.Domain.Rules;
using Xunit;

namespace NileWings.UnitTests;

public class GeoMathTests
{
    // Real airport coordinates, same pairs as the spec's distance table.
    private static readonly (string Code, double Lat, double Lon) Caires = ("CAI", 30.1219, 31.4056);

    [Theory]
    [InlineData(30.1219, 31.4056, 23.9644, 32.8200, 698.84)]  // CAI -> ASW
    [InlineData(30.1219, 31.4056, 27.9773, 34.3950, 375.88)]  // CAI -> SSH
    [InlineData(30.1219, 31.4056, 25.6710, 32.7066, 511.15)]  // CAI -> LXR
    [InlineData(30.1219, 31.4056, 27.1783, 33.7994, 402.09)]  // CAI -> HRG
    [InlineData(30.1219, 31.4056, 30.9177, 29.6961, 186.13)]  // CAI -> HBE
    [InlineData(27.1783, 33.7994, 25.6710, 32.7066, 199.83)]  // HRG -> LXR
    [InlineData(25.6710, 32.7066, 23.9644, 32.8200, 190.11)]  // LXR -> ASW
    public void Haversine_matches_the_published_distances(double lat1, double lon1, double lat2, double lon2, double expected)
    {
        var km = GeoMath.HaversineKm(lat1, lon1, lat2, lon2);
        Assert.InRange((double)km, expected - 0.05, expected + 0.05);
    }

    [Fact]
    public void Distance_is_symmetric()
    {
        var there = GeoMath.HaversineKm(30.1219, 31.4056, 23.9644, 32.8200);
        var back = GeoMath.HaversineKm(23.9644, 32.8200, 30.1219, 31.4056);
        Assert.Equal(there, back);
    }

    [Fact]
    public void Duration_estimate_is_in_a_sane_range()
    {
        Assert.InRange(GeoMath.EstimateDurationMin(698.84m), 80, 86);
    }
}
