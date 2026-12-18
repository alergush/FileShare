namespace FileShare.Application.Transfers.Dtos;

public sealed record InitiateTransferResponse(
    int TransferId,
    string UploadToken,
    IReadOnlyList<FileUploadResponse> Files);
