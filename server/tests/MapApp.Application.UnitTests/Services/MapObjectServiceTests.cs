using MapApp.Application.Abstractions;
using MapApp.Application.Exceptions;
using MapApp.Application.Services;
using MapApp.Application.UnitTests.Support;
using MapApp.Application.Validation;
using MapApp.Domain.Entities;
using MapApp.Domain.ValueObjects;
using NSubstitute;

namespace MapApp.Application.UnitTests.Services;

public class MapObjectServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly IMapObjectRepository _repository = Substitute.For<IMapObjectRepository>();
    private readonly MapObjectService _service;

    public MapObjectServiceTests()
    {
        _service = new MapObjectService(_repository, new CreateMapObjectBatchValidator(), new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task CreateManyAsync_stores_all_objects_in_one_call_and_returns_them_in_order()
    {
        var result = await _service.CreateManyAsync(
            [Requests.MapObject("marker", "M"), Requests.MapObject("mdi:truck", "T")],
            CancellationToken.None);

        await _repository.Received(1).AddManyAsync(
            Arg.Is<IReadOnlyList<MapObject>>(list =>
                list.Count == 2 && list[0].Symbol == SymbolKey.Marker && list[1].Symbol == new SymbolKey("mdi:truck")),
            Arg.Any<CancellationToken>());
        Assert.Equal(["M", "T"], result.Select(o => o.Name));
        Assert.Equal(["marker", "mdi:truck"], result.Select(o => o.Symbol));
        Assert.All(result, o => Assert.Equal([34.78, 32.08], o.Geometry.Coordinates));
    }

    [Fact]
    public async Task CreateManyAsync_defaults_name_to_symbol_display_name()
    {
        var result = await _service.CreateManyAsync([Requests.MapObject("mdi:truck-delivery", name: null)], CancellationToken.None);

        Assert.Equal("Truck delivery", Assert.Single(result).Name);
    }

    [Fact]
    public async Task CreateManyAsync_stores_nothing_when_any_item_is_invalid()
    {
        await Assert.ThrowsAsync<RequestValidationException>(() => _service.CreateManyAsync(
            [Requests.MapObject(), Requests.MapObject("Not A Key!")],
            CancellationToken.None));

        await _repository.DidNotReceiveWithAnyArgs().AddManyAsync(default!, default);
    }

    [Fact]
    public async Task GetAllAsync_maps_every_object()
    {
        var stored = MapObject.Create("M", SymbolKey.Marker, new(1, 2), Now.UtcDateTime);
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns([stored]);

        var dto = Assert.Single(await _service.GetAllAsync(CancellationToken.None));

        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal([2.0, 1.0], dto.Geometry.Coordinates);
    }

    [Fact]
    public async Task DeleteAsync_returns_what_the_repository_reports()
    {
        var id = Guid.NewGuid();
        _repository.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(true);

        Assert.True(await _service.DeleteAsync(id, CancellationToken.None));
    }
}
