using MapApp.Domain.Exceptions;
using MapApp.Domain.Rules;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.Entities;

/// <summary>A single point on the map, drawn as a marker or a custom symbol (see <see cref="SymbolKey"/>).</summary>
public sealed class MapObject
{
    private MapObject(Guid id, string name, SymbolKey symbol, GeoPoint location, DateTime createdAtUtc)
    {
        Id = id;
        Name = name;
        Symbol = symbol;
        Location = location;
        CreatedAtUtc = createdAtUtc;
    }

    /// <summary>Unique identifier, assigned when the object is created.</summary>
    public Guid Id { get; }

    /// <summary>Display name shown in the Map Data table.</summary>
    public string Name { get; }

    /// <summary>How the object is drawn.</summary>
    public SymbolKey Symbol { get; }

    /// <summary>Where the object is.</summary>
    public GeoPoint Location { get; }

    /// <summary>When the object was created, in UTC, to the millisecond (see <see cref="TimestampRules"/>).</summary>
    public DateTime CreatedAtUtc { get; }

    /// <summary>Creates a new map object with a fresh identifier.</summary>
    /// <exception cref="DomainValidationException">The name is invalid.</exception>
    public static MapObject Create(string? name, SymbolKey symbol, GeoPoint location, DateTime createdAtUtc) =>
        Rehydrate(Guid.NewGuid(), name, symbol, location, createdAtUtc);

    /// <summary>Rebuilds an object that already exists (for example, loaded from storage). Validates it again.</summary>
    /// <exception cref="DomainValidationException">The stored data is invalid.</exception>
    public static MapObject Rehydrate(Guid id, string? name, SymbolKey symbol, GeoPoint location, DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        ArgumentNullException.ThrowIfNull(location);

        if (id == Guid.Empty)
        {
            throw new DomainValidationException("Map object id must not be empty.");
        }

        return new MapObject(id, NameRules.Normalize(name), symbol, location, TimestampRules.Normalize(createdAtUtc));
    }
}
