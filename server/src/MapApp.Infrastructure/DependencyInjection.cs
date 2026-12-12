using MapApp.Application.Abstractions;
using MapApp.Infrastructure.Persistence;
using MapApp.Infrastructure.Persistence.Health;
using MapApp.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MapApp.Infrastructure;

/// <summary>Registers the Infrastructure layer's services.</summary>
public static class DependencyInjection
{
    /// <summary>Adds MongoDB, the repositories, index creation and the health check.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<MongoOptions>()
            .Bind(configuration.GetSection(MongoOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // One client per app: MongoClient is thread-safe and pools connections.
        services.AddSingleton<IMongoClient>(sp =>
            new MongoClient(sp.GetRequiredService<IOptions<MongoOptions>>().Value.ConnectionString));
        services.AddSingleton<MongoContext>();

        services.AddSingleton<IPolygonRepository, MongoPolygonRepository>();
        services.AddSingleton<IMapObjectRepository, MongoMapObjectRepository>();

        services.AddHostedService<MongoIndexInitializer>();
        services.AddHealthChecks().AddCheck<MongoHealthCheck>("mongo");

        return services;
    }
}
