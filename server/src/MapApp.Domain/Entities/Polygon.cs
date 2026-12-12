using MapApp.Domain.Exceptions;
using MapApp.Domain.Rules;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.Entities;

/// <summary>
/// A closed area on the map, defined by its vertices.
/// <para>
/// <see cref="Vertices"/> is stored as an <b>open</b> ring: the first vertex is not repeated at the end.
/// Use <see cref="ClosedRing"/> when a closed ring is needed (for example for GeoJSON).
/// </para>
/// </summary>
public sealed class Polygon
{
    /// <summary>Fewest distinct vertices a polygon can have.</summary>
    public const int MinVertexCount = 3;

    /// <summary>Most vertices a polygon can have (keeps payloads and documents small).</summary>
    public const int MaxVertexCount = 1000;

    private Polygon(Guid id, string name, IReadOnlyList<GeoPoint> vertices, DateTime createdAtUtc)
    {
        Id = id;
        Name = name;
        Vertices = vertices;
        CreatedAtUtc = createdAtUtc;
    }

    /// <summary>Unique identifier, assigned when the polygon is created.</summary>
    public Guid Id { get; }

    /// <summary>Display name shown in the Map Data table.</summary>
    public string Name { get; }

    /// <summary>The vertices as an open ring (first vertex not repeated).</summary>
    public IReadOnlyList<GeoPoint> Vertices { get; }

    /// <summary>When the polygon was created, in UTC, to the millisecond (see <see cref="TimestampRules"/>).</summary>
    public DateTime CreatedAtUtc { get; }

    /// <summary>Creates a new polygon with a fresh identifier.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="vertices">Vertices as an open or closed ring. A closing vertex and consecutive duplicates are removed.</param>
    /// <param name="createdAtUtc">Creation time in UTC.</param>
    /// <exception cref="DomainValidationException">The name or the vertices are invalid.</exception>
    public static Polygon Create(string? name, IEnumerable<GeoPoint> vertices, DateTime createdAtUtc) =>
        Rehydrate(Guid.NewGuid(), name, vertices, createdAtUtc);

    /// <summary>Rebuilds a polygon that already exists (for example, loaded from storage). Validates it again.</summary>
    /// <exception cref="DomainValidationException">The stored data is invalid.</exception>
    public static Polygon Rehydrate(Guid id, string? name, IEnumerable<GeoPoint> vertices, DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(vertices);

        if (id == Guid.Empty)
        {
            throw new DomainValidationException("Polygon id must not be empty.");
        }

        return new Polygon(id, NameRules.Normalize(name), NormalizeRing(vertices), TimestampRules.Normalize(createdAtUtc));
    }

    /// <summary>Returns the vertices as a closed ring: the first vertex repeated at the end.</summary>
    public IReadOnlyList<GeoPoint> ClosedRing() => [.. Vertices, Vertices[0]];

    /// <summary>
    /// The area centroid, computed with the shoelace formula on longitude/latitude.
    /// This is accurate for the small polygons a user draws by hand. If the area is near zero,
    /// it falls back to the average of the vertices.
    /// </summary>
    /// <remarks>
    /// Coordinates are taken relative to the first vertex. With raw values such as 34.78,
    /// the cross products of nearly equal numbers cancel out and lose most of their precision.
    /// </remarks>
    public GeoPoint Centroid()
    {
        var origin = Vertices[0];
        double twiceArea = 0, cx = 0, cy = 0;

        for (var i = 0; i < Vertices.Count; i++)
        {
            var a = Vertices[i];
            var b = Vertices[(i + 1) % Vertices.Count];
            double ax = a.Longitude - origin.Longitude, ay = a.Latitude - origin.Latitude;
            double bx = b.Longitude - origin.Longitude, by = b.Latitude - origin.Latitude;
            var cross = (ax * by) - (bx * ay);
            twiceArea += cross;
            cx += (ax + bx) * cross;
            cy += (ay + by) * cross;
        }

        if (Math.Abs(twiceArea) < 1e-18)
        {
            return new GeoPoint(Vertices.Average(v => v.Latitude), Vertices.Average(v => v.Longitude));
        }

        return new GeoPoint(
            origin.Latitude + (cy / (3 * twiceArea)),
            origin.Longitude + (cx / (3 * twiceArea)));
    }

    /// <summary>
    /// Removes consecutive duplicates and a closing vertex, then checks the vertex count
    /// and that no vertex appears twice (MongoDB's 2dsphere index rejects such rings).
    /// </summary>
    private static List<GeoPoint> NormalizeRing(IEnumerable<GeoPoint> vertices)
    {
        var ring = new List<GeoPoint>();
        foreach (var vertex in vertices)
        {
            ArgumentNullException.ThrowIfNull(vertex);
            if (ring.Count == 0 || ring[^1] != vertex)
            {
                ring.Add(vertex);
            }
        }

        if (ring.Count > 1 && ring[0] == ring[^1])
        {
            ring.RemoveAt(ring.Count - 1);
        }

        if (ring.Count < MinVertexCount)
        {
            throw new DomainValidationException(
                $"A polygon needs at least {MinVertexCount} distinct vertices, got {ring.Count}.");
        }

        if (ring.Count > MaxVertexCount)
        {
            throw new DomainValidationException(
                $"A polygon can have at most {MaxVertexCount} vertices, got {ring.Count}.");
        }

        if (ring.Distinct().Count() != ring.Count)
        {
            throw new DomainValidationException("A polygon must not visit the same vertex twice.");
        }

        return ring;
    }
}
