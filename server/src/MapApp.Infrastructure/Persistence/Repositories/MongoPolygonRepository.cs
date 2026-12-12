using MapApp.Application.Abstractions;
using MapApp.Domain.Entities;
using MapApp.Domain.Exceptions;
using MapApp.Infrastructure.Persistence.Documents;
using MapApp.Infrastructure.Persistence.Mapping;
using MongoDB.Driver;

namespace MapApp.Infrastructure.Persistence.Repositories;

/// <summary>MongoDB implementation of <see cref="IPolygonRepository"/>.</summary>
public sealed class MongoPolygonRepository(MongoContext context) : IPolygonRepository
{
    private readonly IMongoCollection<PolygonDocument> _collection = context.Polygons;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Polygon>> GetAllAsync(CancellationToken cancellationToken)
    {
        var documents = await _collection
            .Find(FilterDefinition<PolygonDocument>.Empty)
            .SortBy(d => d.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return documents.Select(DocumentMapper.ToEntity).ToList();
    }

    /// <inheritdoc />
    /// <exception cref="DomainValidationException">MongoDB rejected the geometry (for example, edges cross).</exception>
    public async Task AddAsync(Polygon polygon, CancellationToken cancellationToken)
    {
        try
        {
            await _collection
                .InsertOneAsync(DocumentMapper.ToDocument(polygon), cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == MongoErrorCodes.CannotExtractGeoKeys)
        {
            throw new DomainValidationException("The polygon is not valid: its edges must not cross each other.", ex);
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _collection
            .DeleteOneAsync(d => d.Id == id, cancellationToken)
            .ConfigureAwait(false);

        return result.DeletedCount > 0;
    }

    /// <inheritdoc />
    public Task DeleteAllAsync(CancellationToken cancellationToken) =>
        _collection.DeleteManyAsync(FilterDefinition<PolygonDocument>.Empty, cancellationToken);
}
