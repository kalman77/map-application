using MapApp.Domain.Entities;

namespace MapApp.Application.Abstractions;

/// <summary>Persistence port for polygons. Implemented in the Infrastructure layer.</summary>
public interface IPolygonRepository
{
    /// <summary>Returns every stored polygon, oldest first.</summary>
    Task<IReadOnlyList<Polygon>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Stores a new polygon.</summary>
    Task AddAsync(Polygon polygon, CancellationToken cancellationToken);

    /// <summary>Deletes one polygon. Returns <c>false</c> if it did not exist.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Deletes every polygon.</summary>
    Task DeleteAllAsync(CancellationToken cancellationToken);
}
