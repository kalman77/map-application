namespace MapApp.Api.IntegrationTests.Support;

/// <summary>Request bodies as anonymous objects, so the tests check the real JSON contract.</summary>
internal static class Payloads
{
    /// <summary>A square around Tel Aviv, sent as an open ring.</summary>
    public static object Square(string name = "Area") => new
    {
        name,
        geometry = new
        {
            type = "Polygon",
            coordinates = new[] { new[] { new[] { 34.78, 32.08 }, new[] { 34.79, 32.08 }, new[] { 34.79, 32.09 }, new[] { 34.78, 32.09 } } },
        },
    };

    /// <summary>A "bow tie": well-formed GeoJSON whose edges cross, which MongoDB's 2dsphere index rejects.</summary>
    public static object BowTie() => new
    {
        name = "Bow tie",
        geometry = new
        {
            type = "Polygon",
            coordinates = new[] { new[] { new[] { 0.0, 0.0 }, new[] { 2.0, 2.0 }, new[] { 2.0, 0.0 }, new[] { 0.0, 2.0 }, new[] { 0.0, 0.0 } } },
        },
    };

    public static object MapObject(string symbol, string name, double lon = 34.78, double lat = 32.08) => new
    {
        name,
        symbol,
        geometry = new { type = "Point", coordinates = new[] { lon, lat } },
    };
}
