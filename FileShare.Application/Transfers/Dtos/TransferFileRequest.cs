namespace FileShare.Application.Transfers.Dtos;

public sealed record TransferFileRequest(
    string FileName,
    string? ContentType,
    long SizeBytes);
