namespace FileShare.Api.Auth;

public sealed record TokenResult(string AccessToken, DateTime ExpiresAt);
