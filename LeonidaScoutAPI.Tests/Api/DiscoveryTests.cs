using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LeonidaScoutAPI.Tests.Api;

[Collection("Api")]
public class DiscoveryTests
{
    private readonly LeonidaScoutFactory _factory;

    public DiscoveryTests(LeonidaScoutFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_ValidDiscovery_Returns201AndWorksOutTheRegion()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var discovery = await TestPlayers.PostDiscoveryAsync(player.Client, "vice-city");

        Assert.Equal("vice-city", discovery.GetProperty("regionSlug").GetString());
        Assert.Equal(player.Username, discovery.GetProperty("author").GetString());
    }

    [Fact]
    public async Task Post_OutsideTheMap_Returns400WithTheField()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await player.Client.PostAsJsonAsync("/api/v1/discoveries", new
        {
            title = "Far away",
            description = "Outside the map",
            type = "Secret",
            x = 99999,
            y = 0
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var fields = json.GetProperty("details").EnumerateArray().Select(d => d.GetProperty("field").GetString());
        Assert.Contains("x", fields);
    }

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/discoveries", new
        {
            title = "No token",
            description = "Should not work",
            type = "Secret",
            x = 0,
            y = 0
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Edit_ByAnotherPlayer_Returns403()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var other = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");

        var response = await other.Client.PutAsJsonAsync("/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32(), new
        {
            title = "Not mine",
            description = "Should not work",
            type = "Other",
            x = 0,
            y = 0
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ByAdmin_Returns204AndItIsGone()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var admin = await TestPlayers.CreateAdminAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");
        var url = "/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32();

        var deleted = await admin.DeleteAsync(url);
        var afterwards = await _factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterwards.StatusCode);
    }

    [Fact]
    public async Task Feed_WrongSort_Returns400()
    {
        var response = await _factory.CreateClient().GetAsync("/api/v1/discoveries?sort=random");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
