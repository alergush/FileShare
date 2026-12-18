using System.Net;

using FileShare.Application.Transfers.Dtos;
using FileShare.Domain.Common;

namespace FileShare.Application.Transfers;

public interface ITransferService
{
    Task<Result<InitiateTransferResponse>> InitiateAsync(
        InitiateTransferRequest request,
        int? userId,
        IPAddress ipAddress,
        CancellationToken cancellationToken = default);

    Task<Result<CompleteTransferResponse>> CompleteAsync(
        int transferId,
        CompleteTransferRequest request,
        int? userId,
        CancellationToken cancellationToken = default);
}
