using MapApp.Application.Contracts.Polygons;

namespace MapApp.Application.Services;

/// <summary>Use cases for polygons.</summary>
public interface IPolygonService
{
    /// <summary>Returns every stored polygon.</summary>
    Task<IReadOnlyList<PolygonDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Validates and stores a new polygon, and returns it as stored.</summary>
    /// <exception cref="Exceptions.RequestValidationException">The request is malformed.</exception>
    /// <exception cref="Domain.Exceptions.DomainValidationException">The geometry breaks a domain rule.</exception>
    Task<PolygonDto> CreateAsync(CreatePolygonRequest request, CancellationToken cancellationToken);

    /// <summary>Deletes one polygon. Returns <c>false</c> if it did not exist.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Deletes every polygon.</summary>
    Task DeleteAllAsync(CancellationToken cancellationToken);
}
