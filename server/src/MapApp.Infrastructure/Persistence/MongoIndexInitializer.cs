using MapApp.Infrastructure.Persistence.Documents;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;

namespace MapApp.Infrastructure.Persistence;

/// <summary>
/// Creates the 2dsphere indexes on <c>geometry</c> when the app starts.
/// Creating an index that already exists does nothing, so this is safe on every start.
/// </summary>
public sealed class MongoIndexInitializer(MongoContext context) : IHostedService
{
    /// <inheritdoc />
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await context.Polygons.Indexes.CreateOneAsync(
            new CreateIndexModel<PolygonDocument>(
                Builders<PolygonDocument>.IndexKeys.Geo2DSphere(d => d.Geometry)),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await context.Objects.Indexes.CreateOneAsync(
            new CreateIndexModel<MapObjectDocument>(
                Builders<MapObjectDocument>.IndexKeys.Geo2DSphere(d => d.Geometry)),
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
