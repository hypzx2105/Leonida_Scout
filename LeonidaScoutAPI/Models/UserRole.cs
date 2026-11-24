using System.Text.Json.Serialization;

namespace LeonidaScoutAPI.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Player,
    Admin
}
