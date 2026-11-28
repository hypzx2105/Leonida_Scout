using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace LeonidaScoutAPI.Tests.Api;

[Collection("Api")]
public class RatingAndProgressTests
{
    private readonly LeonidaScoutFactory _factory;

    public RatingAndProgressTests(LeonidaScoutFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Rate_OwnDiscovery_Returns403()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");

        var response = await author.Client.PutAsJsonAsync(
            "/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32() + "/rating", new { stars = 5 });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task MarkDone_ShowsInMyProgress()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var player = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");

        await player.Client.PutAsync("/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32() + "/completion", null);
        var progress = await player.Client.GetFromJsonAsync<JsonElement>("/api/v1/users/me/progress");

        var viceCity = progress.EnumerateArray().First(p => p.GetProperty("regionSlug").GetString() == "vice-city");
        Assert.Equal(1, viceCity.GetProperty("done").GetInt32());
    }
}
