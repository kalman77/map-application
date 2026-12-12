using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;

namespace MapApp.Infrastructure.Persistence.Health;

/// <summary>Reports healthy when MongoDB answers a <c>ping</c>.</summary>
public sealed class MongoHealthCheck(MongoContext mongo) : IHealthCheck
{
    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await mongo.Database
                .RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            return HealthCheckResult.Healthy("MongoDB is reachable.");
        }
#pragma warning disable CA1031 // A health check must report failure instead of throwing.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            return HealthCheckResult.Unhealthy("MongoDB is unreachable.", ex);
        }
    }
}
