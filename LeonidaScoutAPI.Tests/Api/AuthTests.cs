using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LeonidaScoutAPI.Tests.Api;

[Collection("Api")]
public class AuthTests
{
    private readonly LeonidaScoutFactory _factory;

    public AuthTests(LeonidaScoutFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_NewPlayer_Returns201AndAToken()
    {
        var client = _factory.CreateClient();
        var username = "new_" + Guid.NewGuid().ToString("N").Substring(0, 8);

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = username,
            email = username + "@test.dev",
            password = "Password123"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrEmpty(json.GetProperty("token").GetString()));
    }

    [Fact]
    public async Task Register_EmailAlreadyUsed_Returns409()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = "other_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            email = player.Username + "@test.dev",
            password = "Password123"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Register_BadData_Returns400WithTheFields()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = "x",
            email = "not-an-email",
            password = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(3, json.GetProperty("details").GetArrayLength());
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = player.Username + "@test.dev",
            password = "WrongPassword"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithoutToken_Returns401InTheErrorFormat()
    {
        var response = await _factory.CreateClient().GetAsync("/api/v1/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(401, json.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Profile_NeverShowsTheEmail()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var json = await _factory.CreateClient().GetFromJsonAsync<JsonElement>("/api/v1/users/" + player.Username);

        Assert.Equal(player.Username, json.GetProperty("username").GetString());
        Assert.False(json.TryGetProperty("email", out _));
    }
}
