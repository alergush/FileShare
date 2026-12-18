using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace FileShare.Application.Transfers;

internal static class UploadTokenGenerator
{
    private const int TokenSizeBytes = 32;

    public static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenSizeBytes));

    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
