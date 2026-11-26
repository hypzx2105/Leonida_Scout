using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Services;

public static class RegionFinder
{
    // region with the closest centre, no square root needed because it only compares
    public static Region FindClosest(List<Region> regions, double x, double y)
    {
        return regions
            .OrderBy(r => Math.Pow(r.CentreX - x, 2) + Math.Pow(r.CentreY - y, 2))
            .First();
    }
}
