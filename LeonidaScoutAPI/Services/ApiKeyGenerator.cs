using System.Security.Cryptography;
using System.Text;

namespace LeonidaScoutAPI.Services;

public static class ApiKeyGenerator
{
    // "ls_" + 32 random bytes as hex
    public static string NewKey()
    {
        return "ls_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLower();
    }

    // plain SHA256 is fine here, the key is long and random (not like a password)
    public static string Hash(string key)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
    }
}
