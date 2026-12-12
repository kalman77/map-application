namespace MapApp.Application.Contracts.GeoJson;

/// <summary>A GeoJSON Point. <see cref="Coordinates"/> is <c>[longitude, latitude]</c>.</summary>
public sealed record GeoJsonPointDto
{
    /// <summary>Always <c>"Point"</c>.</summary>
    public string? Type { get; init; } = GeoJsonTypes.Point;

    /// <summary>The position as <c>[longitude, latitude]</c>.</summary>
    public IReadOnlyList<double>? Coordinates { get; init; }
}
