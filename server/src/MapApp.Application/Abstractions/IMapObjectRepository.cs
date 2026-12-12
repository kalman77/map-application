using MapApp.Domain.Entities;

namespace MapApp.Application.Abstractions;

/// <summary>Persistence port for map objects. Implemented in the Infrastructure layer.</summary>
public interface IMapObjectRepository
{
    /// <summary>Returns every stored object, oldest first.</summary>
    Task<IReadOnlyList<MapObject>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Stores several new objects in one operation.</summary>
    Task AddManyAsync(IReadOnlyList<MapObject> mapObjects, CancellationToken cancellationToken);

    /// <summary>Deletes one object. Returns <c>false</c> if it did not exist.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
