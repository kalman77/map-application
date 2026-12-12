using MapApp.Application.Abstractions;
using MapApp.Domain.Entities;
using MapApp.Infrastructure.Persistence.Documents;
using MapApp.Infrastructure.Persistence.Mapping;
using MongoDB.Driver;

namespace MapApp.Infrastructure.Persistence.Repositories;

/// <summary>MongoDB implementation of <see cref="IMapObjectRepository"/>.</summary>
public sealed class MongoMapObjectRepository(MongoContext context) : IMapObjectRepository
{
    private readonly IMongoCollection<MapObjectDocument> _collection = context.Objects;

    /// <inheritdoc />
    public async Task<IReadOnlyList<MapObject>> GetAllAsync(CancellationToken cancellationToken)
    {
        var documents = await _collection
            .Find(FilterDefinition<MapObjectDocument>.Empty)
            .SortBy(d => d.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return documents.Select(DocumentMapper.ToEntity).ToList();
    }

    /// <inheritdoc />
    public Task AddManyAsync(IReadOnlyList<MapObject> mapObjects, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mapObjects);
        return _collection.InsertManyAsync(
            mapObjects.Select(DocumentMapper.ToDocument),
            new InsertManyOptions { IsOrdered = true },
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _collection
            .DeleteOneAsync(d => d.Id == id, cancellationToken)
            .ConfigureAwait(false);

        return result.DeletedCount > 0;
    }
}
