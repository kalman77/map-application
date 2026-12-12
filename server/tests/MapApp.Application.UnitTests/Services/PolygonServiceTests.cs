using MapApp.Application.Abstractions;
using MapApp.Application.Exceptions;
using MapApp.Application.Services;
using MapApp.Application.UnitTests.Support;
using MapApp.Application.Validation;
using MapApp.Domain.Entities;
using MapApp.Domain.Exceptions;
using NSubstitute;

namespace MapApp.Application.UnitTests.Services;

public class PolygonServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly IPolygonRepository _repository = Substitute.For<IPolygonRepository>();
    private readonly PolygonService _service;

    public PolygonServiceTests()
    {
        _service = new PolygonService(_repository, new CreatePolygonRequestValidator(), new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task CreateAsync_stores_the_polygon_and_returns_it()
    {
        var dto = await _service.CreateAsync(Requests.Polygon("Area"), CancellationToken.None);

        await _repository.Received(1).AddAsync(
            Arg.Is<Polygon>(p => p.Id == dto.Id && p.Name == "Area" && p.Vertices.Count == 4),
            Arg.Any<CancellationToken>());
        Assert.Equal("Area", dto.Name);
        Assert.Equal(Now.UtcDateTime, dto.CreatedAtUtc);
        Assert.Equal(5, dto.Geometry.Coordinates![0].Count); // closed ring
        Assert.Equal([1.0, 1.0], dto.Centroid.Coordinates);
    }

    [Fact]
    public async Task CreateAsync_uses_default_name_when_none_given()
    {
        var dto = await _service.CreateAsync(Requests.Polygon(name: null), CancellationToken.None);

        Assert.Equal(PolygonService.DefaultName, dto.Name);
    }

    [Fact]
    public async Task CreateAsync_rejects_invalid_request_without_storing()
    {
        var request = Requests.Polygon() with { Geometry = null };

        var ex = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.CreateAsync(request, CancellationToken.None));

        Assert.Contains("Geometry", ex.Errors.Keys);
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task CreateAsync_rejects_geometry_that_breaks_domain_rules()
    {
        // Well-formed GeoJSON, but the same vertex is visited twice.
        var request = Requests.Polygon() with
        {
            Geometry = Requests.Square() with
            {
                Coordinates = [[[0.0, 0.0], [2.0, 0.0], [2.0, 2.0], [2.0, 0.0], [0.0, 2.0], [0.0, 0.0]]],
            },
        };

        await Assert.ThrowsAsync<DomainValidationException>(() => _service.CreateAsync(request, CancellationToken.None));
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task GetAllAsync_maps_every_polygon()
    {
        var stored = Polygon.Create("A", [new(0, 0), new(0, 1), new(1, 1)], Now.UtcDateTime);
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns([stored]);

        var result = await _service.GetAllAsync(CancellationToken.None);

        Assert.Equal(stored.Id, Assert.Single(result).Id);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_returns_what_the_repository_reports(bool existed)
    {
        var id = Guid.NewGuid();
        _repository.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(existed);

        Assert.Equal(existed, await _service.DeleteAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAllAsync_delegates_to_repository()
    {
        await _service.DeleteAllAsync(CancellationToken.None);

        await _repository.Received(1).DeleteAllAsync(Arg.Any<CancellationToken>());
    }
}
