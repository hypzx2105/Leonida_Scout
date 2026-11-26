using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

public class TitleSort : IDiscoverySort
{
    public IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries)
    {
        return discoveries.OrderBy(d => d.Title).ThenBy(d => d.Id);
    }
}
