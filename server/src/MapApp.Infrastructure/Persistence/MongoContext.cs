using MapApp.Infrastructure.Persistence.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MapApp.Infrastructure.Persistence;

/// <summary>Gives typed access to the application's MongoDB collections.</summary>
public sealed class MongoContext
{
    /// <summary>Opens the configured database.</summary>
    public MongoContext(IMongoClient client, IOptions<MongoOptions> options)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(options);

        var settings = options.Value;
        Database = client.GetDatabase(settings.DatabaseName);
        Polygons = Database.GetCollection<PolygonDocument>(settings.PolygonsCollection);
        Objects = Database.GetCollection<MapObjectDocument>(settings.ObjectsCollection);
    }

    /// <summary>The application database.</summary>
    public IMongoDatabase Database { get; }

    /// <summary>The <c>polygons</c> collection.</summary>
    public IMongoCollection<PolygonDocument> Polygons { get; }

    /// <summary>The <c>objects</c> collection.</summary>
    public IMongoCollection<MapObjectDocument> Objects { get; }
}
