using MapApp.Application.Contracts.MapObjects;
using MapApp.Application.UnitTests.Support;
using MapApp.Application.Validation;

namespace MapApp.Application.UnitTests.Validation;

public class CreateMapObjectBatchValidatorTests
{
    private readonly CreateMapObjectBatchValidator _validator = new();

    [Fact]
    public void Valid_batch_passes()
    {
        var result = _validator.Validate([Requests.MapObject("marker"), Requests.MapObject("jeep"), Requests.MapObject("mdi:tank")]);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Empty_batch_fails()
    {
        Assert.False(_validator.Validate(Array.Empty<CreateMapObjectRequest>()).IsValid);
    }

    [Fact]
    public void Errors_are_reported_per_item()
    {
        var result = _validator.Validate([Requests.MapObject(), Requests.MapObject("Tank!")]);

        Assert.Contains(result.Errors, e => e.PropertyName == "items[1].Symbol");
    }

    [Fact]
    public void Missing_geometry_fails()
    {
        var result = _validator.Validate([Requests.MapObject() with { Geometry = null }]);

        Assert.Contains(result.Errors, e => e.PropertyName == "items[0].Geometry");
    }

    [Fact]
    public void Missing_point_coordinates_fail_without_throwing()
    {
        var result = _validator.Validate([Requests.MapObject() with { Geometry = new() { Coordinates = null } }]);

        Assert.Contains(result.Errors, e => e.PropertyName == "items[0].Geometry.Coordinates");
    }

    [Fact]
    public void Point_out_of_range_fails()
    {
        var result = _validator.Validate([Requests.MapObject() with { Geometry = Requests.Point(200, 0) }]);

        Assert.False(result.IsValid);
    }
}
