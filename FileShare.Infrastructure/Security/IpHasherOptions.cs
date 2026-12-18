using System.ComponentModel.DataAnnotations;

namespace FileShare.Infrastructure.Security;

public sealed class IpHasherOptions
{
    public const string SectionName = "IpHasher";

    [Required, MinLength(32)] public string Key { get; init; } = string.Empty;
}
