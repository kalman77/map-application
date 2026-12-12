using MapApp.Application.Contracts.GeoJson;
using MapApp.Application.UnitTests.Support;
using MapApp.Application.Validation;

namespace MapApp.Application.UnitTests.Validation;

public class CreatePolygonRequestValidatorTests
{
    private readonly CreatePolygonRequestValidator _validator = new();

    [Fact]
    public void Valid_request_passes()
    {
        Assert.True(_validator.Validate(Requests.Polygon()).IsValid);
    }

    [Fact]
    public void Missing_geometry_fails()
    {
        var result = _validator.Validate(Requests.Polygon() with { Geometry = null });

        Assert.Contains(result.Errors, e => e.PropertyName == "Geometry");
    }

    [Fact]
    public void Wrong_type_fails()
    {
        var result = _validator.Validate(Requests.Polygon() with { Geometry = Requests.Square() with { Type = "Point" } });

        Assert.Contains(result.Errors, e => e.PropertyName == "Geometry.Type");
    }

    [Fact]
    public void Missing_coordinates_fail_without_throwing()
    {
        var result = _validator.Validate(Requests.Polygon() with { Geometry = new GeoJsonPolygonDto { Coordinates = null } });

        Assert.Contains(result.Errors, e => e.PropertyName == "Geometry.Coordinates");
    }

    [Fact]
    public void Holes_are_rejected()
    {
        var square = Requests.Square();
        var withHole = square with { Coordinates = [square.Coordinates![0], square.Coordinates[0]] };

        var result = _validator.Validate(Requests.Polygon() with { Geometry = withHole });

        Assert.Contains(result.Errors, e => e.PropertyName == "Geometry.Coordinates");
    }

    [Fact]
    public void Ring_with_too_few_positions_fails()
    {
        var geometry = new GeoJsonPolygonDto { Coordinates = [[[0.0, 0.0], [1.0, 1.0]]] };

        var result = _validator.Validate(Requests.Polygon() with { Geometry = geometry });

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(181, 0)]
    [InlineData(0, 91)]
    public void Out_of_range_position_fails(double lon, double lat)
    {
        var geometry = new GeoJsonPolygonDto { Coordinates = [[[0.0, 0.0], [lon, lat], [1.0, 1.0], [0.0, 0.0]]] };

        var result = _validator.Validate(Requests.Polygon() with { Geometry = geometry });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Position_with_three_numbers_fails()
    {
        var geometry = new GeoJsonPolygonDto { Coordinates = [[[0.0, 0.0, 5.0], [1.0, 0.0], [1.0, 1.0], [0.0, 0.0]]] };

        Assert.False(_validator.Validate(Requests.Polygon() with { Geometry = geometry }).IsValid);
    }

    [Fact]
    public void Name_that_is_too_long_fails()
    {
        var result = _validator.Validate(Requests.Polygon(new string('a', 101)));

        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }
}
