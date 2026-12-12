using MapApp.Application.Contracts.GeoJson;

namespace MapApp.Application.Contracts.MapObjects;

/// <summary>One item in the body of <c>POST /api/objects</c>.</summary>
public sealed record CreateMapObjectRequest
{
    /// <summary>Optional display name. Defaults to a name derived from the symbol ("mdi:truck" gives "Truck").</summary>
    public string? Name { get; init; }

    /// <summary>The symbol: <c>"marker"</c>, <c>"jeep"</c>, or an icon key such as <c>"mdi:truck"</c>.</summary>
    public string? Symbol { get; init; }

    /// <summary>The object's position.</summary>
    public GeoJsonPointDto? Geometry { get; init; }
}
