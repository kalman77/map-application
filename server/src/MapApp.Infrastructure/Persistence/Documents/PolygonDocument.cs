using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver.GeoJsonObjectModel;

namespace MapApp.Infrastructure.Persistence.Documents;

/// <summary>How a polygon is stored in MongoDB. <see cref="Geometry"/> is a GeoJSON Polygon.</summary>
public sealed class PolygonDocument
{
    /// <summary>The polygon's id, stored as a standard UUID.</summary>
    [BsonId]
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; set; }

    /// <summary>Display name.</summary>
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>The shape as a GeoJSON Polygon (indexed with 2dsphere).</summary>
    [BsonElement("geometry")]
    public GeoJsonPolygon<GeoJson2DGeographicCoordinates> Geometry { get; set; } = null!;

    /// <summary>Creation time in UTC.</summary>
    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAtUtc { get; set; }
}
