using MapApp.Domain.Entities;
using MapApp.Domain.Exceptions;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.UnitTests.Entities;

public class MapObjectTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_assigns_all_fields()
    {
        var location = new GeoPoint(32, 34);
        var symbol = new SymbolKey("mdi:truck");

        var mapObject = MapObject.Create(" Truck 1 ", symbol, location, Now);

        Assert.NotEqual(Guid.Empty, mapObject.Id);
        Assert.Equal("Truck 1", mapObject.Name);
        Assert.Equal(symbol, mapObject.Symbol);
        Assert.Equal(location, mapObject.Location);
        Assert.Equal(Now, mapObject.CreatedAtUtc);
    }

    [Fact]
    public void Rehydrate_rejects_empty_id()
    {
        Assert.Throws<DomainValidationException>(
            () => MapObject.Rehydrate(Guid.Empty, "x", SymbolKey.Marker, new GeoPoint(0, 0), Now));
    }

    [Fact]
    public void Create_keeps_the_creation_time_to_the_millisecond()
    {
        var mapObject = MapObject.Create("M", SymbolKey.Marker, new GeoPoint(32, 34), Now.AddTicks(9_999));

        Assert.Equal(Now, mapObject.CreatedAtUtc);
    }
}
