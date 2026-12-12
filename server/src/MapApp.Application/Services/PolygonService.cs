using FluentValidation;
using MapApp.Application.Abstractions;
using MapApp.Application.Contracts.Polygons;
using MapApp.Application.Mapping;
using MapApp.Application.Validation;
using MapApp.Domain.Entities;

namespace MapApp.Application.Services;

/// <summary>Default implementation of <see cref="IPolygonService"/>.</summary>
public sealed class PolygonService(
    IPolygonRepository repository,
    IValidator<CreatePolygonRequest> validator,
    TimeProvider timeProvider) : IPolygonService
{
    /// <summary>Name used when the request does not give one.</summary>
    public const string DefaultName = "Polygon";

    /// <inheritdoc />
    public async Task<IReadOnlyList<PolygonDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var polygons = await repository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return polygons.Select(PolygonMapper.ToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<PolygonDto> CreateAsync(CreatePolygonRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var result = await validator.ValidateAsync(request, cancellationToken).ConfigureAwait(false);
        result.ThrowIfInvalid();

        var polygon = Polygon.Create(
            string.IsNullOrWhiteSpace(request.Name) ? DefaultName : request.Name,
            GeoJsonMapper.ToExteriorRing(request.Geometry!),
            timeProvider.GetUtcNow().UtcDateTime);

        await repository.AddAsync(polygon, cancellationToken).ConfigureAwait(false);
        return PolygonMapper.ToDto(polygon);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        repository.DeleteAsync(id, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAllAsync(CancellationToken cancellationToken) =>
        repository.DeleteAllAsync(cancellationToken);
}
