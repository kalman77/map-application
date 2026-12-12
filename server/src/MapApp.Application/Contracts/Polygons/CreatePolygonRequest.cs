using MapApp.Application.Contracts.GeoJson;

namespace MapApp.Application.Contracts.Polygons;

/// <summary>Body of <c>POST /api/polygons</c>.</summary>
public sealed record CreatePolygonRequest
{
    /// <summary>Optional display name. Defaults to "Polygon".</summary>
    public string? Name { get; init; }

    /// <summary>The polygon's shape. The ring may be sent open or closed.</summary>
    public GeoJsonPolygonDto? Geometry { get; init; }
}
