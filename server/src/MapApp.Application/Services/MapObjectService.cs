using FluentValidation;
using MapApp.Application.Abstractions;
using MapApp.Application.Contracts.MapObjects;
using MapApp.Application.Mapping;
using MapApp.Application.Validation;
using MapApp.Domain.Entities;
using MapApp.Domain.ValueObjects;

namespace MapApp.Application.Services;

/// <summary>Default implementation of <see cref="IMapObjectService"/>.</summary>
public sealed class MapObjectService(
    IMapObjectRepository repository,
    IValidator<IReadOnlyList<CreateMapObjectRequest>> validator,
    TimeProvider timeProvider) : IMapObjectService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<MapObjectDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var mapObjects = await repository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return mapObjects.Select(MapObjectMapper.ToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MapObjectDto>> CreateManyAsync(
        IReadOnlyList<CreateMapObjectRequest> requests,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);

        var result = await validator.ValidateAsync(requests, cancellationToken).ConfigureAwait(false);
        result.ThrowIfInvalid();

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var mapObjects = requests.Select(request => ToEntity(request, now)).ToList();

        await repository.AddManyAsync(mapObjects, cancellationToken).ConfigureAwait(false);
        return mapObjects.Select(MapObjectMapper.ToDto).ToList();
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        repository.DeleteAsync(id, cancellationToken);

    private static MapObject ToEntity(CreateMapObjectRequest request, DateTime now)
    {
        var symbol = new SymbolKey(request.Symbol);
        var name = string.IsNullOrWhiteSpace(request.Name) ? symbol.DisplayName() : request.Name;
        return MapObject.Create(name, symbol, GeoJsonMapper.ToGeoPoint(request.Geometry!.Coordinates!), now);
    }
}
