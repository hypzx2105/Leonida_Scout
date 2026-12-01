namespace LeonidaScoutClient.Services;

public static class TimeAgo
{
    // how long ago something was posted, like 5 min ago or 3 days ago
    public static string Show(DateTime date)
    {
        var time = DateTime.UtcNow - date.ToUniversalTime();

        if (time.TotalMinutes < 1)
        {
            return "just now";
        }

        if (time.TotalHours < 1)
        {
            return (int)time.TotalMinutes + " min ago";
        }

        if (time.TotalDays < 1)
        {
            return (int)time.TotalHours + "h ago";
        }

        if (time.TotalDays < 2)
        {
            return "yesterday";
        }

        if (time.TotalDays < 30)
        {
            return (int)time.TotalDays + " days ago";
        }

        return date.ToString("d MMM yyyy");
    }
}
