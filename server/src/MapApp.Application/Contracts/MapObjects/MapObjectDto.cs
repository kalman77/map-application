using MapApp.Application.Contracts.GeoJson;

namespace MapApp.Application.Contracts.MapObjects;

/// <summary>A stored map object, as returned by the API.</summary>
public sealed record MapObjectDto
{
    /// <summary>Unique identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Display name.</summary>
    public required string Name { get; init; }

    /// <summary>The symbol: <c>"marker"</c>, <c>"jeep"</c>, or an icon key such as <c>"mdi:truck"</c>.</summary>
    public required string Symbol { get; init; }

    /// <summary>The object's position.</summary>
    public required GeoJsonPointDto Geometry { get; init; }

    /// <summary>Creation time in UTC.</summary>
    public required DateTime CreatedAtUtc { get; init; }
}
