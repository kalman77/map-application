using MapApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Testcontainers.MongoDb;

namespace MapApp.Api.IntegrationTests.Support;

/// <summary>Runs the real API against a throwaway MongoDB container.</summary>
public sealed class MapAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _mongo = new MongoDbBuilder("mongo:7").Build();

    public async Task InitializeAsync() => await _mongo.StartAsync();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _mongo.DisposeAsync();
    }

    /// <summary>Removes every document so each test starts from an empty database (indexes are kept).</summary>
    public async Task ResetDatabaseAsync()
    {
        var context = Services.GetRequiredService<MongoContext>();
        await context.Polygons.DeleteManyAsync(FilterDefinition<Infrastructure.Persistence.Documents.PolygonDocument>.Empty);
        await context.Objects.DeleteManyAsync(FilterDefinition<Infrastructure.Persistence.Documents.MapObjectDocument>.Empty);
    }

    /// <summary>The database the API uses, for checking what was stored.</summary>
    public IMongoDatabase Database => Services.GetRequiredService<MongoContext>().Database;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Mongo:ConnectionString", _mongo.GetConnectionString());
        builder.UseSetting("Mongo:DatabaseName", "mapapp_tests");
    }
}
