using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LeonidaScoutAPI.Tests.Api;

[Collection("Api")]
public class MapTests
{
    private readonly LeonidaScoutFactory _factory;

    public MapTests(LeonidaScoutFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Regions_WithoutKeyOrToken_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/v1/regions");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Regions_WithToken_ReturnsTheSixRegions()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var regions = await player.Client.GetFromJsonAsync<JsonElement>("/api/v1/regions");

        Assert.Equal(6, regions.GetArrayLength());
    }

    [Fact]
    public async Task ApiKey_WorksUntilItIsRevoked()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var created = await player.Client.PostAsJsonAsync("/api/v1/api-keys", new { name = "test key" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var key = await created.Content.ReadFromJsonAsync<JsonElement>();

        var keyClient = _factory.CreateClient();
        keyClient.DefaultRequestHeaders.Add("X-Api-Key", key.GetProperty("key").GetString());

        var before = await keyClient.GetAsync("/api/v1/regions");
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);

        var revoked = await player.Client.DeleteAsync("/api/v1/api-keys/" + key.GetProperty("id").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);

        var after = await keyClient.GetAsync("/api/v1/regions");
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }

    [Fact]
    public async Task Region_UnknownSlug_Returns404()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await player.Client.GetAsync("/api/v1/regions/nowhere");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Places_LimitTooBig_Returns400()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await player.Client.GetAsync("/api/v1/places?limit=501");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
