using System.ComponentModel.DataAnnotations;

namespace FileShare.Infrastructure.Storage;

public sealed class S3Options
{
    public const string SectionName = "Storage";

    [Required, Url] public string ServiceUrl { get; init; } = string.Empty;
    [Required] public string AccessKey { get; init; } = string.Empty;
    [Required] public string SecretKey { get; init; } = string.Empty;
    [Required] public string BucketName { get; init; } = string.Empty;
    [Required] public string Region { get; init; } = string.Empty;
    public bool ForcePathStyle { get; init; }
    [Range(1, 60)] public int UploadUrlExpirationMinutes { get; init; }
    [Range(1, 60)] public int DownloadUrlExpirationMinutes { get; init; }
    [Range(1, 1000)] public int MaxConnectionsPerServer { get; init; }
}
