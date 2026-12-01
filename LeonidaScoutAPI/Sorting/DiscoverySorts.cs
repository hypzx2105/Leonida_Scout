namespace LeonidaScoutAPI.Sorting;

// picks the strategy from the sort value, a minus at the start means descending like in the REST notes
public static class DiscoverySorts
{
    private static readonly Dictionary<string, IDiscoverySort> Sorts = new Dictionary<string, IDiscoverySort>
    {
        ["-createdAt"] = new NewestFirstSort(),
        ["createdAt"] = new OldestFirstSort(),
        ["title"] = new TitleSort(),
        ["-rating"] = new TopRatedSort(),
        ["trending"] = new TrendingSort()
    };

    public static IEnumerable<string> Options => Sorts.Keys;

    public static IDiscoverySort? Get(string sort)
    {
        return Sorts.GetValueOrDefault(sort);
    }
}
