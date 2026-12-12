using System.Net;
using System.Net.Http.Json;
using MapApp.Api.IntegrationTests.Support;
using MapApp.Application.Contracts.Polygons;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MapApp.Api.IntegrationTests.Endpoints;

public class PolygonsEndpointTests(MapAppFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Post_then_get_returns_the_saved_polygon()
    {
        var post = await Client.PostAsJsonAsync("/api/polygons", Payloads.Square("Area"));

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<PolygonDto>();
        Assert.NotNull(created);
        Assert.Equal("Area", created.Name);
        Assert.Equal(5, created.Geometry.Coordinates![0].Count); // server closed the ring
        Assert.Equal(34.785, created.Centroid.Coordinates![0], precision: 9);
        Assert.Equal(32.085, created.Centroid.Coordinates[1], precision: 9);

        var all = await Client.GetFromJsonAsync<List<PolygonDto>>("/api/polygons");
        Assert.Equal(created.Id, Assert.Single(all!).Id);
    }

    [Fact]
    public async Task Polygon_is_stored_as_GeoJSON()
    {
        await Client.PostAsJsonAsync("/api/polygons", Payloads.Square());

        var doc = await Factory.Database.GetCollection<BsonDocument>("polygons").Find(FilterDefinition<BsonDocument>.Empty).SingleAsync();
        var geometry = doc["geometry"].AsBsonDocument;

        Assert.Equal("Polygon", geometry["type"].AsString);
        var firstPosition = geometry["coordinates"][0][0].AsBsonArray;
        Assert.Equal(34.78, firstPosition[0].AsDouble); // longitude first
        Assert.Equal(32.08, firstPosition[1].AsDouble);
    }

    [Fact]
    public async Task Post_with_malformed_geometry_returns_400_with_field_errors()
    {
        var response = await Client.PostAsJsonAsync("/api/polygons", new { name = "x", geometry = new { type = "Point" } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Geometry.Type", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Post_self_intersecting_polygon_returns_400_and_stores_nothing()
    {
        var response = await Client.PostAsJsonAsync("/api/polygons", Payloads.BowTie());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await Client.GetFromJsonAsync<List<PolygonDto>>("/api/polygons"))!);
    }

    [Fact]
    public async Task Delete_removes_the_polygon_and_then_returns_404()
    {
        var created = await (await Client.PostAsJsonAsync("/api/polygons", Payloads.Square())).Content.ReadFromJsonAsync<PolygonDto>();

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync($"/api/polygons/{created!.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.DeleteAsync($"/api/polygons/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_all_removes_every_polygon()
    {
        await Client.PostAsJsonAsync("/api/polygons", Payloads.Square("A"));
        await Client.PostAsJsonAsync("/api/polygons", Payloads.Square("B"));

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync("/api/polygons")).StatusCode);
        Assert.Empty((await Client.GetFromJsonAsync<List<PolygonDto>>("/api/polygons"))!);
    }

    [Fact]
    public async Task Post_returns_the_same_timestamp_that_a_later_get_returns()
    {
        // MongoDB stores dates to the millisecond, so the POST response must not carry finer ticks.
        var created = await (await Client.PostAsJsonAsync("/api/polygons", Payloads.Square()))
            .Content.ReadFromJsonAsync<PolygonDto>();

        var stored = (await Client.GetFromJsonAsync<List<PolygonDto>>("/api/polygons"))!.Single();

        Assert.Equal(created!.CreatedAtUtc, stored.CreatedAtUtc);
    }
}
