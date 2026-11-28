using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LeonidaScoutAPI.Tests.Api;

[Collection("Api")]
public class RatingAndProgressTests
{
    private readonly LeonidaScoutFactory _factory;

    public RatingAndProgressTests(LeonidaScoutFactory factory)
    {
        _factory = factory;
    }

    private static async Task<JsonElement> RateAsync(HttpClient client, int discoveryId, int stars)
    {
        var response = await client.PutAsJsonAsync("/api/v1/discoveries/" + discoveryId + "/rating", new { stars = stars });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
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
    public async Task Rate_Twice_ReplacesTheOldRating()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var rater = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");
        var id = discovery.GetProperty("id").GetInt32();

        await RateAsync(rater.Client, id, 2);
        var result = await RateAsync(rater.Client, id, 5);

        Assert.Equal(1, result.GetProperty("ratingCount").GetInt32());
        Assert.Equal(5.0, result.GetProperty("averageStars").GetDouble());
    }

    [Fact]
    public async Task Verified_NeedsThreeRatingsWithAnAverageOfFour()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");
        var id = discovery.GetProperty("id").GetInt32();

        var first = await TestPlayers.CreateAsync(_factory);
        var second = await TestPlayers.CreateAsync(_factory);
        var third = await TestPlayers.CreateAsync(_factory);

        await RateAsync(first.Client, id, 4);
        var afterTwo = await RateAsync(second.Client, id, 5);
        var afterThree = await RateAsync(third.Client, id, 4);

        Assert.False(afterTwo.GetProperty("verified").GetBoolean());
        Assert.True(afterThree.GetProperty("verified").GetBoolean());
    }

    [Fact]
    public async Task Progress_MarkDoneAndUndo_ChangesTheDoneCount()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var player = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");
        var url = "/api/v1/discoveries/" + discovery.GetProperty("id").GetInt32() + "/completion";

        var marked = await player.Client.PutAsync(url, null);
        var afterMark = await GetViceCityDoneAsync(player.Client);

        var undone = await player.Client.DeleteAsync(url);
        var afterUndo = await GetViceCityDoneAsync(player.Client);

        Assert.Equal(HttpStatusCode.NoContent, marked.StatusCode);
        Assert.Equal(1, afterMark);
        Assert.Equal(HttpStatusCode.NoContent, undone.StatusCode);
        Assert.Equal(0, afterUndo);
    }

    private static async Task<int> GetViceCityDoneAsync(HttpClient client)
    {
        var progress = await client.GetFromJsonAsync<JsonElement>("/api/v1/users/me/progress");
        var viceCity = progress.EnumerateArray().First(p => p.GetProperty("regionSlug").GetString() == "vice-city");
        return viceCity.GetProperty("done").GetInt32();
    }

    [Fact]
    public async Task Profile_WantedLevelComesFromStarsReceived()
    {
        var author = await TestPlayers.CreateAsync(_factory);
        var rater = await TestPlayers.CreateAsync(_factory);
        var discovery = await TestPlayers.PostDiscoveryAsync(author.Client, "vice-city");

        await RateAsync(rater.Client, discovery.GetProperty("id").GetInt32(), 5);
        var profile = await _factory.CreateClient().GetFromJsonAsync<JsonElement>("/api/v1/users/" + author.Username);

        Assert.Equal(1, profile.GetProperty("postCount").GetInt32());
        Assert.Equal(5, profile.GetProperty("starsReceived").GetInt32());
        Assert.Equal(1, profile.GetProperty("wantedLevel").GetInt32());
        Assert.Equal("Rookie", profile.GetProperty("badge").GetString());
    }
}
