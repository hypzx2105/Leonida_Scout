namespace LeonidaScoutAPI.Services;

public static class Reputation
{
    // stars received needed for each wanted level
    private static readonly List<int> StarsForLevel = new List<int> { 1, 10, 25, 50, 100 };

    public static int GetWantedLevel(int starsReceived)
    {
        var level = 0;

        foreach (var stars in StarsForLevel)
        {
            if (starsReceived >= stars)
            {
                level++;
            }
        }

        return level;
    }

    // badge goes up with the number of posts
    public static string GetBadge(int postCount)
    {
        if (postCount >= 30)
        {
            return "Legend";
        }

        if (postCount >= 15)
        {
            return "Explorer";
        }

        if (postCount >= 5)
        {
            return "Scout";
        }

        if (postCount >= 1)
        {
            return "Rookie";
        }

        return "Tourist";
    }
}
