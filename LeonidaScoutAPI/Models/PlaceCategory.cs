using System.Text.Json.Serialization;

namespace LeonidaScoutAPI.Models;

// shows as text in the JSON
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlaceCategory
{
    Landmark,
    Business,
    Transport,
    Nature
}
