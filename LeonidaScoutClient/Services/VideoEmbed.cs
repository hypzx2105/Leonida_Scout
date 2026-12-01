using System.Web;

namespace LeonidaScoutClient.Services;

public static class VideoEmbed
{
    // the API only allows YouTube and Streamable, this gives the player link for an iframe
    // https://developers.google.com/youtube/player_parameters
    public static string GetUrl(string videoUrl)
    {
        var uri = new Uri(videoUrl);

        // youtube.com/watch?v=abc
        if (uri.Host.EndsWith("youtube.com"))
        {
            var id = HttpUtility.ParseQueryString(uri.Query)["v"];
            return "https://www.youtube.com/embed/" + id;
        }

        // youtu.be/abc
        if (uri.Host == "youtu.be")
        {
            return "https://www.youtube.com/embed" + uri.AbsolutePath;
        }

        // streamable.com/abc
        return "https://streamable.com/e" + uri.AbsolutePath;
    }
}
