using System.Net;
using System.Net.Http.Json;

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
    public async Task Post_ValidDiscovery_GetsTheRightRegion()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var discovery = await TestPlayers.PostDiscoveryAsync(player.Client, "vice-city");

        Assert.Equal("vice-city", discovery.GetProperty("regionSlug").GetString());
    }

    [Fact]
    public async Task Post_OutsideTheMap_Returns400()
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
    public async Task Delete_ByAdmin_Returns204()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var admin = await TestPlayers.CreateAdminAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");

        var response = await admin.DeleteAsync("/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32());

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
