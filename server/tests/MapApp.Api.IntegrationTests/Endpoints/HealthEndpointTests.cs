using System.Net;
using MapApp.Api.IntegrationTests.Support;

namespace MapApp.Api.IntegrationTests.Endpoints;

public class HealthEndpointTests(MapAppFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Health_is_ok_when_MongoDB_is_reachable()
    {
        var response = await Client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
