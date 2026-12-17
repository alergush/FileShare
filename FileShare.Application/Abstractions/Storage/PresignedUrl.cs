namespace FileShare.Application.Abstractions.Storage;

public sealed record PresignedUrl(string Url, DateTime ExpiresAt);
