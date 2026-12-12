using MapApp.Application.Contracts.GeoJson;

namespace MapApp.Application.Contracts.Polygons;

/// <summary>A stored polygon, as returned by the API.</summary>
public sealed record PolygonDto
{
    /// <summary>Unique identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Display name.</summary>
    public required string Name { get; init; }

    /// <summary>The shape, with a closed ring.</summary>
    public required GeoJsonPolygonDto Geometry { get; init; }

    /// <summary>The area centroid, used for the polygon's row in the Map Data table.</summary>
    public required GeoJsonPointDto Centroid { get; init; }

    /// <summary>Creation time in UTC.</summary>
    public required DateTime CreatedAtUtc { get; init; }
}
