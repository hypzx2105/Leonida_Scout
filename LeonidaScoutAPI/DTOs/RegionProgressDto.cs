namespace LeonidaScoutAPI.DTOs;

public class RegionProgressDto
{
    public string RegionSlug { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public int Done { get; set; }
    public int Total { get; set; }

    public int Percent
    {
        get
        {
            if (Total == 0)
            {
                return 0;
            }

            return (int)Math.Round(Done * 100.0 / Total);
        }
    }
}
