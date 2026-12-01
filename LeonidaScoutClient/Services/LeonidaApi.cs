using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Security.Cryptography;
using LeonidaScoutClient.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace LeonidaScoutClient.Services;

public class LeonidaApi
{
    // same limit as the API
    public const long MaxPhotoBytes = 5 * 1024 * 1024;

    private readonly HttpClient _http;
    private readonly ProtectedSessionStorage _storage;

    public LeonidaApi(HttpClient http, IConfiguration configuration, ProtectedSessionStorage storage)
    {
        _http = http;
        _storage = storage;

        // the client has its own API key so the map works without logging in
        var apiKey = configuration["Api:Key"];

        if (!string.IsNullOrEmpty(apiKey))
        {
            _http.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }
    }

    // who is logged in, it only lasts while the tab is open
    public string? Username { get; private set; }
    public string? Role { get; private set; }

    public bool IsLoggedIn
    {
        get { return Username != null; }
    }

    public bool IsAdmin
    {
        get { return Role == "Admin"; }
    }

    public async Task<List<RegionModel>> GetRegionsAsync()
    {
        return await _http.GetFromJsonAsync<List<RegionModel>>("regions") ?? new List<RegionModel>();
    }

    // the API gives max 500 places at a time so it keeps asking until it has all of them
    public async Task<List<PlaceModel>> GetPlacesAsync()
    {
        var places = new List<PlaceModel>();
        PagedResult<PlaceModel>? page;

        do
        {
            page = await _http.GetFromJsonAsync<PagedResult<PlaceModel>>("places?limit=500&offset=" + places.Count);
            places.AddRange(page!.Items);
        }
        while (page.Items.Count > 0 && places.Count < page.Total);

        return places;
    }

    public async Task<List<DiscoveryModel>> GetDiscoveriesAsync(string sort, string region = "", string author = "")
    {
        var url = "discoveries?limit=50&sort=" + sort;

        if (region != "")
        {
            url += "&region=" + region;
        }

        if (author != "")
        {
            url += "&author=" + author;
        }

        var feed = await _http.GetFromJsonAsync<PagedResult<DiscoveryModel>>(url);
        return feed?.Items ?? new List<DiscoveryModel>();
    }

    // map.js builds the popups itself so it needs the full photo links
    public async Task<List<DiscoveryModel>> GetMapDiscoveriesAsync()
    {
        var discoveries = await GetDiscoveriesAsync("-createdAt");

        foreach (var discovery in discoveries)
        {
            if (discovery.PhotoUrl != null)
            {
                discovery.PhotoUrl = GetPhotoUrl(discovery.PhotoUrl);
            }
        }

        return discoveries;
    }

    public async Task<DiscoveryModel?> GetDiscoveryAsync(int id)
    {
        var response = await _http.GetAsync("discoveries/" + id);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<DiscoveryModel>();
    }

    public async Task<ProfileModel?> GetProfileAsync(string username)
    {
        var response = await _http.GetAsync("users/" + username);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<ProfileModel>();
    }

    public async Task<List<RegionProgressModel>> GetProgressAsync()
    {
        return await _http.GetFromJsonAsync<List<RegionProgressModel>>("users/me/progress") ?? new List<RegionProgressModel>();
    }

    public async Task<List<DiscoveryModel>> GetNotDoneAsync(string regionSlug)
    {
        return await _http.GetFromJsonAsync<List<DiscoveryModel>>("users/me/progress/" + regionSlug) ?? new List<DiscoveryModel>();
    }

    // local photos come back as a path like /uploads/photo.jpg so they need the API address in front, Azure ones are full links
    public string GetPhotoUrl(string photoUrl)
    {
        return new Uri(_http.BaseAddress!, photoUrl).ToString();
    }

    // these return null if it worked, or the message to show on the page
    public async Task<string?> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { email, password });
        return await SaveLoginAsync(response);
    }

    public async Task<string?> RegisterAsync(string username, string email, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/register", new { username, email, password });
        return await SaveLoginAsync(response);
    }

    // posts the discovery first, then the photo goes up with the id the API gave it
    public async Task<string?> PostDiscoveryAsync(NewDiscoveryModel discovery, IBrowserFile? photo)
    {
        var response = await _http.PostAsJsonAsync("discoveries", discovery);

        if (!response.IsSuccessStatusCode)
        {
            return await GetErrorAsync(response);
        }

        if (photo == null)
        {
            return null;
        }

        var created = await response.Content.ReadFromJsonAsync<DiscoveryModel>();

        // sent as a form file called photo, same as in Postman
        using var content = new MultipartFormDataContent();
        var file = new StreamContent(photo.OpenReadStream(MaxPhotoBytes));
        file.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        content.Add(file, "photo", photo.Name);

        var photoResponse = await _http.PostAsync("discoveries/" + created!.Id + "/photo", content);
        return await CheckAsync(photoResponse);
    }

    public async Task<string?> RateAsync(int id, int stars)
    {
        var response = await _http.PutAsJsonAsync("discoveries/" + id + "/rating", new { stars });
        return await CheckAsync(response);
    }

    public async Task<string?> MarkDoneAsync(int id)
    {
        var response = await _http.PutAsync("discoveries/" + id + "/completion", null);
        return await CheckAsync(response);
    }

    public async Task<string?> UndoDoneAsync(int id)
    {
        var response = await _http.DeleteAsync("discoveries/" + id + "/completion");
        return await CheckAsync(response);
    }

    public async Task<string?> DeleteDiscoveryAsync(int id)
    {
        var response = await _http.DeleteAsync("discoveries/" + id);
        return await CheckAsync(response);
    }

    // a discovery doesn't say if I did it, but the API can list the ones I haven't done in its region
    public async Task<bool> IsDoneAsync(DiscoveryModel discovery)
    {
        var notDone = await GetNotDoneAsync(discovery.RegionSlug);
        return !notDone.Any(d => d.Id == discovery.Id);
    }

    // the login is also saved in the browser for this tab so a refresh doesn't log you out, ASP.NET encrypts it
    // https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/protected-browser-storage
    public async Task RestoreLoginAsync()
    {
        try
        {
            var saved = await _storage.GetAsync<AuthResponse>("login");

            if (saved.Success && saved.Value != null && saved.Value.ExpiresAt > DateTime.UtcNow)
            {
                UseLogin(saved.Value);
            }
        }
        catch (CryptographicException)
        {
            // it can't be read if the keys changed, so you just log in again
        }
    }

    public async Task LogOutAsync()
    {
        await _storage.DeleteAsync("login");
    }

    private async Task<string?> SaveLoginAsync(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            return await GetErrorAsync(response);
        }

        var login = await response.Content.ReadFromJsonAsync<AuthResponse>();
        UseLogin(login!);
        await _storage.SetAsync("login", login!);
        return null;
    }

    private void UseLogin(AuthResponse login)
    {
        Username = login.Username;
        Role = login.Role;

        // every request after this one sends the token
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
    }

    private static async Task<string?> CheckAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return null;
        }

        return await GetErrorAsync(response);
    }

    // errors come as an ErrorDto, the first detail says which field was wrong
    private static async Task<string> GetErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>();

            if (error != null && error.Details.Count > 0)
            {
                return error.Details[0].Issue;
            }

            if (error != null && error.Message != "")
            {
                return error.Message;
            }
        }
        catch (JsonException)
        {
            // too many requests has no json body
        }

        return "Something went wrong, try again.";
    }
}
