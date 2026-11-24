using System.Security.Claims;
using System.Text.Encodings.Web;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace LeonidaScoutAPI.Auth;

// custom auth scheme that reads the X-Api-Key header
// based on the MS Learn authentication overview (authentication handlers):
// https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
public class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "ApiKey";
    public const string HeaderName = "X-Api-Key";

    private readonly IApiKeyRepository _apiKeyRepository;

    public ApiKeyAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
        UrlEncoder encoder, IApiKeyRepository apiKeyRepository)
        : base(options, logger, encoder)
    {
        _apiKeyRepository = apiKeyRepository;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // no header -> nothing to check here, the JWT can still work
        if (!Request.Headers.TryGetValue(HeaderName, out var headerValue) || string.IsNullOrWhiteSpace(headerValue))
        {
            return AuthenticateResult.NoResult();
        }

        var apiKey = await _apiKeyRepository.FindActiveAsync(headerValue.ToString());

        if (apiKey == null)
        {
            return AuthenticateResult.Fail("Invalid or revoked API key");
        }

        apiKey.LastUsedAt = DateTime.UtcNow;
        await _apiKeyRepository.SaveChangesAsync();

        // no role claim, so a key can only be used for the map data
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, apiKey.UserId.ToString()),
            new Claim(ClaimTypes.Name, apiKey.User!.Username)
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
