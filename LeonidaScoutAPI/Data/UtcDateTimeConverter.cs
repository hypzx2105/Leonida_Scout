using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LeonidaScoutAPI.Data;

// dates are saved in UTC so this marks them as UTC again when reading them
// without it the dates in the JSON come out without the Z
public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}
