using System.Security.Cryptography;

namespace FileShare.Application.Transfers;

internal static class TransferCodeGenerator
{
    public const int CodeLength = 8;

    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static string Generate() => RandomNumberGenerator.GetString(Alphabet, CodeLength);
}
