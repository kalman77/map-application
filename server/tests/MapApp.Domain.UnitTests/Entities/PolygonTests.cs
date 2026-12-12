using MapApp.Domain.Entities;
using MapApp.Domain.Exceptions;
using MapApp.Domain.ValueObjects;

namespace MapApp.Domain.UnitTests.Entities;

public class PolygonTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static readonly GeoPoint A = new(0, 0);
    private static readonly GeoPoint B = new(0, 2);
    private static readonly GeoPoint C = new(2, 2);
    private static readonly GeoPoint D = new(2, 0);

    [Fact]
    public void Create_assigns_id_name_vertices_and_time()
    {
        var polygon = Polygon.Create("Area", [A, B, C], Now);

        Assert.NotEqual(Guid.Empty, polygon.Id);
        Assert.Equal("Area", polygon.Name);
        Assert.Equal([A, B, C], polygon.Vertices);
        Assert.Equal(Now, polygon.CreatedAtUtc);
    }

    [Fact]
    public void Create_removes_closing_vertex_and_consecutive_duplicates()
    {
        var polygon = Polygon.Create("Area", [A, A, B, C, C, A], Now);

        Assert.Equal([A, B, C], polygon.Vertices);
    }

    [Fact]
    public void ClosedRing_repeats_first_vertex_at_end()
    {
        var polygon = Polygon.Create("Area", [A, B, C], Now);

        Assert.Equal([A, B, C, A], polygon.ClosedRing());
    }

    [Fact]
    public void Create_rejects_fewer_than_three_distinct_vertices()
    {
        Assert.Throws<DomainValidationException>(() => Polygon.Create("Area", [A, B, A], Now));
    }

    [Fact]
    public void Create_rejects_a_vertex_visited_twice()
    {
        Assert.Throws<DomainValidationException>(() => Polygon.Create("Area", [A, B, C, B, D], Now));
    }

    [Fact]
    public void Rehydrate_rejects_empty_id()
    {
        Assert.Throws<DomainValidationException>(() => Polygon.Rehydrate(Guid.Empty, "Area", [A, B, C], Now));
    }

    [Fact]
    public void Centroid_of_square_is_its_center()
    {
        var polygon = Polygon.Create("Square", [A, B, C, D], Now);

        var centroid = polygon.Centroid();

        Assert.Equal(1, centroid.Latitude, precision: 9);
        Assert.Equal(1, centroid.Longitude, precision: 9);
    }

    [Fact]
    public void Centroid_is_precise_for_small_polygons_far_from_origin()
    {
        var polygon = Polygon.Create(
            "Tel Aviv",
            [new GeoPoint(32.08, 34.78), new GeoPoint(32.08, 34.79), new GeoPoint(32.09, 34.79), new GeoPoint(32.09, 34.78)],
            Now);

        var centroid = polygon.Centroid();

        Assert.Equal(32.085, centroid.Latitude, precision: 9);
        Assert.Equal(34.785, centroid.Longitude, precision: 9);
    }

    [Fact]
    public void Centroid_does_not_depend_on_winding_order()
    {
        var clockwise = Polygon.Create("cw", [A, B, C, D], Now).Centroid();
        var counterClockwise = Polygon.Create("ccw", [D, C, B, A], Now).Centroid();

        Assert.Equal(clockwise.Latitude, counterClockwise.Latitude, precision: 9);
        Assert.Equal(clockwise.Longitude, counterClockwise.Longitude, precision: 9);
    }

    [Fact]
    public void Centroid_falls_back_to_vertex_average_for_degenerate_polygon()
    {
        var polygon = Polygon.Create("Line", [new GeoPoint(0, 0), new GeoPoint(0, 1), new GeoPoint(0, 2)], Now);

        var centroid = polygon.Centroid();

        Assert.Equal(0, centroid.Latitude, precision: 9);
        Assert.Equal(1, centroid.Longitude, precision: 9);
    }

    [Fact]
    public void Create_keeps_the_creation_time_to_the_millisecond()
    {
        var polygon = Polygon.Create("P", [A, B, C], Now.AddTicks(9_999));

        Assert.Equal(Now, polygon.CreatedAtUtc);
    }
}
