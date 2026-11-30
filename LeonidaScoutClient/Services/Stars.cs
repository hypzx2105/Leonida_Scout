namespace LeonidaScoutClient.Services;

public static class Stars
{
    // 3.6 shows as 4 full stars out of 5
    public static string Show(double value)
    {
        var full = (int)Math.Round(value);
        return new string('★', full) + new string('☆', 5 - full);
    }
}
