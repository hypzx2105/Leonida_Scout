using System.Net;
using System.Net.Http.Json;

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
    public async Task Register_NewPlayer_Returns201()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = "new_player",
            email = "new_player@test.dev",
            password = "Password123"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Register_EmailAlreadyUsed_Returns409()
    {
        var player = await TestPlayers.CreateAsync(_factory);

        var response = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/register", new
        {
            username = "someone_else",
            email = player.Username + "@test.dev",
            password = "Password123"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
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
}
