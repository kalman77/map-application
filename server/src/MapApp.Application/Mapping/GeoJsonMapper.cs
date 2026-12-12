using MapApp.Application.Contracts.GeoJson;
using MapApp.Domain.ValueObjects;

namespace MapApp.Application.Mapping;

/// <summary>
/// Converts between GeoJSON contracts and domain points.
/// GeoJSON positions are <c>[longitude, latitude]</c>; <see cref="GeoPoint"/> takes latitude first.
/// This class is the only place in the Application layer where that order is swapped.
/// </summary>
public static class GeoJsonMapper
{
    /// <summary>Converts a <c>[longitude, latitude]</c> position to a <see cref="GeoPoint"/>.</summary>
    public static GeoPoint ToGeoPoint(IReadOnlyList<double> position)
    {
        ArgumentNullException.ThrowIfNull(position);
        return new GeoPoint(latitude: position[1], longitude: position[0]);
    }

    /// <summary>Converts a <see cref="GeoPoint"/> to a <c>[longitude, latitude]</c> position.</summary>
    public static IReadOnlyList<double> ToPosition(GeoPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);
        return [point.Longitude, point.Latitude];
    }

    /// <summary>Wraps a point in a GeoJSON Point.</summary>
    public static GeoJsonPointDto ToPointDto(GeoPoint point) => new()
    {
        Type = GeoJsonTypes.Point,
        Coordinates = ToPosition(point),
    };

    /// <summary>Builds a GeoJSON Polygon from a closed ring.</summary>
    public static GeoJsonPolygonDto ToPolygonDto(IReadOnlyList<GeoPoint> closedRing)
    {
        ArgumentNullException.ThrowIfNull(closedRing);
        return new GeoJsonPolygonDto
        {
            Type = GeoJsonTypes.Polygon,
            Coordinates = [closedRing.Select(ToPosition).ToList()],
        };
    }

    /// <summary>Reads the exterior ring of an already-validated GeoJSON Polygon.</summary>
    public static IReadOnlyList<GeoPoint> ToExteriorRing(GeoJsonPolygonDto polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        var rings = polygon.Coordinates
            ?? throw new ArgumentException("Polygon has no coordinates.", nameof(polygon));
        return rings[0].Select(ToGeoPoint).ToList();
    }
}
