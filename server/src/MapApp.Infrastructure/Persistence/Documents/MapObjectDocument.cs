using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver.GeoJsonObjectModel;

namespace MapApp.Infrastructure.Persistence.Documents;

/// <summary>How a map object is stored in MongoDB. <see cref="Geometry"/> is a GeoJSON Point.</summary>
public sealed class MapObjectDocument
{
    /// <summary>The object's id, stored as a standard UUID.</summary>
    [BsonId]
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; set; }

    /// <summary>Display name.</summary>
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Symbol key, for example <c>"jeep"</c> or <c>"mdi:truck"</c>.</summary>
    [BsonElement("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>The position as a GeoJSON Point (indexed with 2dsphere).</summary>
    [BsonElement("geometry")]
    public GeoJsonPoint<GeoJson2DGeographicCoordinates> Geometry { get; set; } = null!;

    /// <summary>Creation time in UTC.</summary>
    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAtUtc { get; set; }
}
