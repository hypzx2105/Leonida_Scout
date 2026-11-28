using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace LeonidaScoutAPI.Tests.Api;

public class TestPlayer
{
    public HttpClient Client { get; set; } = null!;
    public string Username { get; set; } = string.Empty;
}

public static class TestPlayers
{
    // new player with a random name, the client already sends its token
    public static async Task<TestPlayer> CreateAsync(LeonidaScoutFactory factory)
    {
        var username = "player_" + Guid.NewGuid().ToString("N").Substring(0, 8);
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = username,
            email = username + "@test.dev",
            password = "Password123"
        });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", json.GetProperty("token").GetString());

        return new TestPlayer { Client = client, Username = username };
    }

    // the admin from appsettings.Development.json
    public static async Task<HttpClient> CreateAdminAsync(LeonidaScoutFactory factory)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@leonidascout.dev",
            password = "AdminPass123"
        });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", json.GetProperty("token").GetString());

        return client;
    }

    // posts a discovery in the middle of a region
    public static async Task<JsonElement> PostDiscoveryAsync(HttpClient client, string regionSlug)
    {
        var region = await client.GetFromJsonAsync<JsonElement>("/api/v1/regions/" + regionSlug);

        var response = await client.PostAsJsonAsync("/api/v1/discoveries", new
        {
            title = "Test spot " + Guid.NewGuid().ToString("N").Substring(0, 6),
            description = "Found while testing",
            type = "Secret",
            x = region.GetProperty("centreX").GetDouble(),
            y = region.GetProperty("centreY").GetDouble()
        });
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
