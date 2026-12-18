namespace FileShare.Application.Transfers.Dtos;

public sealed record InitiateTransferRequest(
    IReadOnlyList<TransferFileRequest> Files,
    int? MaxDownloads,
    int? ExpirationMinutes);
