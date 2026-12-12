using MapApp.Application.Mapping;
using MapApp.Domain.ValueObjects;

namespace MapApp.Application.UnitTests.Mapping;

public class GeoJsonMapperTests
{
    [Fact]
    public void ToGeoPoint_reads_longitude_first()
    {
        var point = GeoJsonMapper.ToGeoPoint([34.78, 32.08]);

        Assert.Equal(32.08, point.Latitude);
        Assert.Equal(34.78, point.Longitude);
    }

    [Fact]
    public void ToPosition_writes_longitude_first()
    {
        Assert.Equal([34.78, 32.08], GeoJsonMapper.ToPosition(new GeoPoint(32.08, 34.78)));
    }

    [Fact]
    public void ToPolygonDto_writes_a_single_ring()
    {
        var ring = new[] { new GeoPoint(0, 0), new GeoPoint(0, 1), new GeoPoint(1, 1), new GeoPoint(0, 0) };

        var dto = GeoJsonMapper.ToPolygonDto(ring);

        Assert.Equal("Polygon", dto.Type);
        Assert.Single(dto.Coordinates!);
        Assert.Equal(4, dto.Coordinates![0].Count);
        Assert.Equal([1.0, 1.0], dto.Coordinates[0][2]);
    }
}
