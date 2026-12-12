namespace MapApp.Api.IntegrationTests.Support;

/// <summary>Gives each test an HTTP client and an empty database.</summary>
[Collection(MongoTestGroup.Name)]
public abstract class IntegrationTestBase(MapAppFactory factory) : IAsyncLifetime
{
    protected MapAppFactory Factory { get; } = factory;

    protected HttpClient Client { get; } = factory.CreateClient();

    public Task InitializeAsync() => Factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
