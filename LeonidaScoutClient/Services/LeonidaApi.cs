using System.Net.Http.Json;
using LeonidaScoutClient.Models;

namespace LeonidaScoutClient.Services;

public class LeonidaApi
{
    private readonly HttpClient _http;

    public LeonidaApi(HttpClient http, IConfiguration configuration)
    {
        _http = http;

        // the client has its own API key so the map works without logging in
        var apiKey = configuration["Api:Key"];

        if (!string.IsNullOrEmpty(apiKey))
        {
            _http.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }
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

    public async Task<List<DiscoveryModel>> GetDiscoveriesAsync(string sort, string region = "")
    {
        var url = "discoveries?limit=50&sort=" + sort;

        if (region != "")
        {
            url += "&region=" + region;
        }

        var feed = await _http.GetFromJsonAsync<PagedResult<DiscoveryModel>>(url);
        return feed?.Items ?? new List<DiscoveryModel>();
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

    // local photos come back as a path like /uploads/photo.jpg so they need the API address in front, Azure ones are full links
    public string GetPhotoUrl(string photoUrl)
    {
        return new Uri(_http.BaseAddress!, photoUrl).ToString();
    }
}
