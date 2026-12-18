using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace FileShare.Application.Transfers;

internal static class UploadTokenGenerator
{
    private const int TokenSizeBytes = 32;

    public static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenSizeBytes));

    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static bool Verify(string token, string expectedHash)
    {
        var actualHashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        var expectedHashBytes = Convert.FromHexString(expectedHash);

        return CryptographicOperations.FixedTimeEquals(actualHashBytes, expectedHashBytes);
    }
}
