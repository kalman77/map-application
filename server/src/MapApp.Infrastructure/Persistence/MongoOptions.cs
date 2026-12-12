using System.ComponentModel.DataAnnotations;

namespace MapApp.Infrastructure.Persistence;

/// <summary>MongoDB connection settings, bound from the <c>Mongo</c> configuration section.</summary>
public sealed class MongoOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Mongo";

    /// <summary>Connection string, for example <c>mongodb://localhost:27017</c>.</summary>
    [Required]
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>Database name.</summary>
    [Required]
    public string DatabaseName { get; set; } = "mapapp";

    /// <summary>Collection that stores polygons.</summary>
    [Required]
    public string PolygonsCollection { get; set; } = "polygons";

    /// <summary>Collection that stores map objects.</summary>
    [Required]
    public string ObjectsCollection { get; set; } = "objects";
}
