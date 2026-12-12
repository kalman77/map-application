using MapApp.Domain.Entities;
using MapApp.Domain.ValueObjects;
using MapApp.Infrastructure.Persistence.Documents;
using MongoDB.Driver.GeoJsonObjectModel;

namespace MapApp.Infrastructure.Persistence.Mapping;

/// <summary>
/// Converts between domain entities and MongoDB documents.
/// <see cref="GeoJson2DGeographicCoordinates"/> takes longitude first; the named arguments make the order explicit.
/// </summary>
public static class DocumentMapper
{
    /// <summary>Polygon entity to document (closed GeoJSON ring).</summary>
    public static PolygonDocument ToDocument(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        return new PolygonDocument
        {
            Id = polygon.Id,
            Name = polygon.Name,
            Geometry = GeoJson.Polygon(polygon.ClosedRing().Select(ToCoordinates).ToArray()),
            CreatedAtUtc = polygon.CreatedAtUtc,
        };
    }

    /// <summary>Document to polygon entity. The entity re-validates the data.</summary>
    public static Polygon ToEntity(PolygonDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var ring = document.Geometry.Coordinates.Exterior.Positions.Select(ToGeoPoint);
        return Polygon.Rehydrate(document.Id, document.Name, ring, document.CreatedAtUtc);
    }

    /// <summary>Map object entity to document.</summary>
    public static MapObjectDocument ToDocument(MapObject mapObject)
    {
        ArgumentNullException.ThrowIfNull(mapObject);
        return new MapObjectDocument
        {
            Id = mapObject.Id,
            Name = mapObject.Name,
            Symbol = mapObject.Symbol.Value,
            Geometry = GeoJson.Point(ToCoordinates(mapObject.Location)),
            CreatedAtUtc = mapObject.CreatedAtUtc,
        };
    }

    /// <summary>Document to map object entity. The entity re-validates the data.</summary>
    public static MapObject ToEntity(MapObjectDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return MapObject.Rehydrate(
            document.Id,
            document.Name,
            new SymbolKey(document.Symbol),
            ToGeoPoint(document.Geometry.Coordinates),
            document.CreatedAtUtc);
    }

    private static GeoJson2DGeographicCoordinates ToCoordinates(GeoPoint point) =>
        new(longitude: point.Longitude, latitude: point.Latitude);

    private static GeoPoint ToGeoPoint(GeoJson2DGeographicCoordinates coordinates) =>
        new(latitude: coordinates.Latitude, longitude: coordinates.Longitude);
}
