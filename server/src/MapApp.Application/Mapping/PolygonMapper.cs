using MapApp.Application.Contracts.Polygons;
using MapApp.Domain.Entities;

namespace MapApp.Application.Mapping;

/// <summary>Maps <see cref="Polygon"/> entities to API contracts.</summary>
public static class PolygonMapper
{
    /// <summary>Builds the API representation of a polygon.</summary>
    public static PolygonDto ToDto(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        return new PolygonDto
        {
            Id = polygon.Id,
            Name = polygon.Name,
            Geometry = GeoJsonMapper.ToPolygonDto(polygon.ClosedRing()),
            Centroid = GeoJsonMapper.ToPointDto(polygon.Centroid()),
            CreatedAtUtc = polygon.CreatedAtUtc,
        };
    }
}
