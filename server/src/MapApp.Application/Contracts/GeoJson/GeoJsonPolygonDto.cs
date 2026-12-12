namespace MapApp.Application.Contracts.GeoJson;

/// <summary>
/// A GeoJSON Polygon with a single exterior ring (holes are not supported).
/// Each position is <c>[longitude, latitude]</c>, and the ring is closed: its last position equals its first.
/// </summary>
public sealed record GeoJsonPolygonDto
{
    /// <summary>Always <c>"Polygon"</c>.</summary>
    public string? Type { get; init; } = GeoJsonTypes.Polygon;

    /// <summary>A list of rings, each a list of <c>[longitude, latitude]</c> positions. Exactly one ring is allowed.</summary>
    public IReadOnlyList<IReadOnlyList<IReadOnlyList<double>>>? Coordinates { get; init; }
}
