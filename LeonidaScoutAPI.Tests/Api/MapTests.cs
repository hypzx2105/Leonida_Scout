using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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
    public async Task Regions_WithoutTokenOrKey_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/v1/regions");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Regions_WithToken_ReturnsSixRegions()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var regions = await player.Client.GetFromJsonAsync<JsonElement>("/api/v1/regions");

        Assert.Equal(6, regions.GetArrayLength());
    }

    [Fact]
    public async Task ApiKey_StopsWorkingWhenRevoked()
    {
        var player = await TestPlayers.CreateAsync(_factory);
        var created = await player.Client.PostAsJsonAsync("/api/v1/api-keys", new { name = "test key" });
        var key = await created.Content.ReadFromJsonAsync<JsonElement>();

        var keyClient = _factory.CreateClient();
        keyClient.DefaultRequestHeaders.Add("X-Api-Key", key.GetProperty("key").GetString());

        var before = await keyClient.GetAsync("/api/v1/regions");
        await player.Client.DeleteAsync("/api/v1/api-keys/" + key.GetProperty("id").GetInt32());
        var after = await keyClient.GetAsync("/api/v1/regions");

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
    }
}
