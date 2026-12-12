using MapApp.Application.Contracts.MapObjects;

namespace MapApp.Application.Services;

/// <summary>Use cases for map objects.</summary>
public interface IMapObjectService
{
    /// <summary>Returns every stored object.</summary>
    Task<IReadOnlyList<MapObjectDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Validates and stores several objects at once. If any item is invalid, nothing is stored.
    /// Returns the objects as stored, in request order.
    /// </summary>
    /// <exception cref="Exceptions.RequestValidationException">The request is malformed.</exception>
    Task<IReadOnlyList<MapObjectDto>> CreateManyAsync(
        IReadOnlyList<CreateMapObjectRequest> requests,
        CancellationToken cancellationToken);

    /// <summary>Deletes one object. Returns <c>false</c> if it did not exist.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
