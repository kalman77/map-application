using System.Net;
using System.Net.Http.Json;
using MapApp.Api.IntegrationTests.Support;
using MapApp.Application.Contracts.MapObjects;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MapApp.Api.IntegrationTests.Endpoints;

public class ObjectsEndpointTests(MapAppFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Post_batch_then_get_returns_all_objects_in_order()
    {
        var post = await Client.PostAsJsonAsync("/api/objects", new[]
        {
            Payloads.MapObject("marker", "Marker 1"),
            Payloads.MapObject("mdi:truck", "Truck 1", lon: 34.8, lat: 32.1),
        });

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<List<MapObjectDto>>();
        Assert.NotNull(created);
        Assert.Equal(["marker", "mdi:truck"], created.Select(o => o.Symbol));

        var all = await Client.GetFromJsonAsync<List<MapObjectDto>>("/api/objects");
        Assert.NotNull(all);
        Assert.Equal(created.Select(o => o.Id), all.Select(o => o.Id));
        Assert.Equal([34.8, 32.1], all[1].Geometry.Coordinates);
    }

    [Fact]
    public async Task Object_is_stored_as_GeoJSON_point()
    {
        await Client.PostAsJsonAsync("/api/objects", new[] { Payloads.MapObject("jeep", "J", lon: 34.8, lat: 32.1) });

        var doc = await Factory.Database.GetCollection<BsonDocument>("objects").Find(FilterDefinition<BsonDocument>.Empty).SingleAsync();

        Assert.Equal("Point", doc["geometry"]["type"].AsString);
        Assert.Equal(new BsonArray { 34.8, 32.1 }, doc["geometry"]["coordinates"].AsBsonArray);
        Assert.Equal("jeep", doc["symbol"].AsString);
    }

    [Fact]
    public async Task Post_with_one_invalid_item_returns_400_and_stores_nothing()
    {
        var response = await Client.PostAsJsonAsync("/api/objects", new[]
        {
            Payloads.MapObject("marker", "ok"),
            Payloads.MapObject("Not A Key!", "bad"),
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("items[1].Symbol", problem!.Errors.Keys);
        Assert.Empty((await Client.GetFromJsonAsync<List<MapObjectDto>>("/api/objects"))!);
    }

    [Fact]
    public async Task Delete_removes_the_object_and_then_returns_404()
    {
        var created = await (await Client.PostAsJsonAsync("/api/objects", new[] { Payloads.MapObject("marker", "M") }))
            .Content.ReadFromJsonAsync<List<MapObjectDto>>();
        var id = created!.Single().Id;

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync($"/api/objects/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.DeleteAsync($"/api/objects/{id}")).StatusCode);
    }

    [Fact]
    public async Task Post_returns_the_same_timestamp_that_a_later_get_returns()
    {
        // MongoDB stores dates to the millisecond, so the POST response must not carry finer ticks.
        var created = await (await Client.PostAsJsonAsync("/api/objects", new[] { Payloads.MapObject("marker", "M") }))
            .Content.ReadFromJsonAsync<List<MapObjectDto>>();

        var stored = (await Client.GetFromJsonAsync<List<MapObjectDto>>("/api/objects"))!.Single();

        Assert.Equal(created!.Single().CreatedAtUtc, stored.CreatedAtUtc);
    }
}
