namespace FileShare.Application.Transfers.Dtos;

public sealed record CompleteTransferResponse(string Code, DateTime ExpiresAt);
