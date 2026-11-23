using System.Text.Json;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Data;

// Based on "Seed the database" from the Microsoft Learn MVC tutorial (part 5):
// https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/working-with-sql
public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new LeonidaScoutContext(
            serviceProvider.GetRequiredService<DbContextOptions<LeonidaScoutContext>>());

        // Look for any regions
        if (context.Regions.Any())
        {
            return;  
        }

        var regions = new List<Region>
        {
            new Region
            {
                Name = "Vice City", Slug = "vice-city", Colour = "#FF3D7F", CentreX = -700, CentreY = 500,
                Description = "The big city on the east coast, with the beaches and the islands in the bay."
            },
            new Region
            {
                Name = "Leonida Keys", Slug = "leonida-keys", Colour = "#22D3EE", CentreX = -2700, CentreY = -6000,
                Description = "The chain of small islands in the south, joined by long bridges."
            },
            new Region
            {
                Name = "Grassrivers", Slug = "grassrivers", Colour = "#34D399", CentreX = -4900, CentreY = -2000,
                Description = "Swamps, mangroves and small towns in the south-west."
            },
            new Region
            {
                Name = "Port Gellhorn", Slug = "port-gellhorn", Colour = "#A855F7", CentreX = -6500, CentreY = 3500,
                Description = "The old port town on the west coast."
            },
            new Region
            {
                Name = "Ambrosia", Slug = "ambrosia", Colour = "#FBBF24", CentreX = -2800, CentreY = 4100,
                Description = "Farms and factories around the big lake in the middle of the state."
            },
            new Region
            {
                Name = "Mount Kalaga", Slug = "mount-kalaga", Colour = "#FB923C", CentreX = -3500, CentreY = 7500,
                Description = "Forests, rivers and hills in the north."
            }
        };

        context.Regions.AddRange(regions);
        context.SaveChanges();

        context.Places.AddRange(LoadPlaces(regions));
        context.SaveChanges();
    }

    // Reads the GTADB landmarks file (CC BY 4.0, gtadb.org and contributors).
    // Each entry looks like: "L1": ["Name, Area, District", [x, y], ..., [tags], ...]
    private static List<Place> LoadPlaces(List<Region> regions)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "SeedData", "landmarks.json");
        var landmarks = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(path))!;

        var places = new List<Place>();

        foreach (var (sourceId, values) in landmarks)
        {
            var address = values[0].GetString() ?? string.Empty;
            var position = values[1];
            var tags = values[6].EnumerateArray().Select(t => t.GetString() ?? string.Empty).ToList();

            // skip places with no position on the map, or that were demolished
            if (position.GetArrayLength() < 2 || tags.Contains("demolished"))
            {
                continue;
            }

            // address is "Name, Area, District". A "?" means the name isn't known yet, so skip it
            var parts = address.Split(',', StringSplitOptions.TrimEntries);
            var name = parts[0];
            if (name == string.Empty || name.Contains('?'))
            {
                continue;
            }

            var x = position[0].GetDouble();
            var y = position[1].GetDouble();

            places.Add(new Place
            {
                SourceId = sourceId,
                Name = name,
                Area = string.Join(", ", parts.Skip(1)),
                Category = GetCategory(tags),
                X = x,
                Y = y,
                RegionId = GetClosestRegion(regions, x, y).Id
            });
        }

        return places;
    }

    private static PlaceCategory GetCategory(List<string> tags)
    {
        if (tags.Contains("natural") || tags.Contains("agriculture"))
        {
            return PlaceCategory.Nature;
        }

        if (tags.Contains("transportation") || tags.Contains("infrastructure"))
        {
            return PlaceCategory.Transport;
        }

        if (tags.Any(t => t is "hotel" or "restaurant" or "retail" or "service" or "office" or "industrial"))
        {
            return PlaceCategory.Business;
        }

        return PlaceCategory.Landmark;
    }

    // The region whose centre is closest to the point (straight line distance)
    public static Region GetClosestRegion(List<Region> regions, double x, double y)
    {
        return regions
            .OrderBy(r => Math.Pow(r.CentreX - x, 2) + Math.Pow(r.CentreY - y, 2))
            .First();
    }
}
