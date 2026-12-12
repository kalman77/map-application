namespace MapApp.Api.IntegrationTests.Support;

/// <summary>Shares one MongoDB container across all integration test classes (they run one after another).</summary>
[CollectionDefinition(Name)]
public sealed class MongoTestGroup : ICollectionFixture<MapAppFactory>
{
    public const string Name = "mongo";
}
