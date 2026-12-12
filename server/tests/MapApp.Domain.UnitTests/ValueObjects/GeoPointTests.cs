using MapApp.Domain.Exceptions;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.UnitTests.ValueObjects;

public class GeoPointTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(-90, -180)]
    [InlineData(90, 180)]
    [InlineData(32.0853, 34.7818)]
    public void Constructor_accepts_coordinates_in_range(double lat, double lon)
    {
        var point = new GeoPoint(lat, lon);

        Assert.Equal(lat, point.Latitude);
        Assert.Equal(lon, point.Longitude);
    }

    [Theory]
    [InlineData(-90.0001, 0)]
    [InlineData(90.0001, 0)]
    [InlineData(0, -180.0001)]
    [InlineData(0, 180.0001)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.PositiveInfinity)]
    public void Constructor_rejects_invalid_coordinates(double lat, double lon)
    {
        Assert.Throws<DomainValidationException>(() => new GeoPoint(lat, lon));
    }

    [Fact]
    public void Points_with_same_coordinates_are_equal()
    {
        Assert.Equal(new GeoPoint(1, 2), new GeoPoint(1, 2));
        Assert.NotEqual(new GeoPoint(1, 2), new GeoPoint(2, 1));
    }
}
