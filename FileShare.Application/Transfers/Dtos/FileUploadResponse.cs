namespace FileShare.Application.Transfers.Dtos;

public sealed record FileUploadResponse(
    int FileId,
    string FileName,
    string ContentType,
    string UploadUrl,
    DateTime UploadUrlExpiresAt);
