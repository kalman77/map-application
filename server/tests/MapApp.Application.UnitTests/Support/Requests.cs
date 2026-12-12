using MapApp.Application.Contracts.GeoJson;
using MapApp.Application.Contracts.MapObjects;
using MapApp.Application.Contracts.Polygons;

namespace MapApp.Application.UnitTests.Support;

/// <summary>Builders for valid requests that tests can tweak with <c>with</c> expressions.</summary>
internal static class Requests
{
    /// <summary>A closed square ring around (lat 1, lon 1), as [lon, lat] positions.</summary>
    public static GeoJsonPolygonDto Square() => new()
    {
        Type = "Polygon",
        Coordinates = [[[0.0, 0.0], [2.0, 0.0], [2.0, 2.0], [0.0, 2.0], [0.0, 0.0]]],
    };

    public static CreatePolygonRequest Polygon(string? name = "Area") => new() { Name = name, Geometry = Square() };

    public static GeoJsonPointDto Point(double lon, double lat) => new() { Type = "Point", Coordinates = [lon, lat] };

    public static CreateMapObjectRequest MapObject(string symbol = "jeep", string? name = "Jeep 1") =>
        new() { Name = name, Symbol = symbol, Geometry = Point(34.78, 32.08) };
}
