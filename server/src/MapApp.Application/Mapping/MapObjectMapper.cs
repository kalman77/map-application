using MapApp.Application.Contracts.MapObjects;
using MapApp.Domain.Entities;

namespace MapApp.Application.Mapping;

/// <summary>Maps <see cref="MapObject"/> entities to API contracts.</summary>
public static class MapObjectMapper
{
    /// <summary>Builds the API representation of a map object.</summary>
    public static MapObjectDto ToDto(MapObject mapObject)
    {
        ArgumentNullException.ThrowIfNull(mapObject);
        return new MapObjectDto
        {
            Id = mapObject.Id,
            Name = mapObject.Name,
            Symbol = mapObject.Symbol.Value,
            Geometry = GeoJsonMapper.ToPointDto(mapObject.Location),
            CreatedAtUtc = mapObject.CreatedAtUtc,
        };
    }
}
