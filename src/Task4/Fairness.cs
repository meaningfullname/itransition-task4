using System.Security.Cryptography;
using System.Text;

namespace Task4;

public static class Fairness
{
    public const int KeyBytes = 32;

    public static byte[] NewKey() => RandomNumberGenerator.GetBytes(KeyBytes);

    public static int PickMove(int count) => RandomNumberGenerator.GetInt32(count);

    // HMAC-SHA256, key as raw bytes, message as UTF-8, result as lowercase hex.
    public static string Hmac(byte[] key, string message) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(message)));
}
