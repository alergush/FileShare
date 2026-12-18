using System.Net;

using FileShare.Application.Abstractions;
using FileShare.Application.Abstractions.Persistence;
using FileShare.Application.Abstractions.Storage;
using FileShare.Application.Transfers.Dtos;
using FileShare.Domain.Common;
using FileShare.Domain.Constants;
using FileShare.Domain.Entities;
using FileShare.Domain.Enums;

namespace FileShare.Application.Transfers;

public sealed class TransferService(
    ISubscriptionRepository subscriptionRepository,
    ITransferRepository transferRepository,
    IFileStorage fileStorage,
    IIpHasher ipHasher,
    IUnitOfWork unitOfWork) : ITransferService
{
    private const long BytesPerMegabyte = 1024L * 1024L;
    private const string DefaultContentType = "application/octet-stream";
    private const int MaxCodeGenerationAttempts = 5;

    public async Task<Result<InitiateTransferResponse>> InitiateAsync(
        InitiateTransferRequest request,
        int? userId,
        IPAddress ipAddress,
        CancellationToken cancellationToken = default)
    {
        var tier = await GetTierAsync(userId, cancellationToken);

        var limitError = CheckLimits(request, tier);

        if (limitError is not null)
        {
            return limitError;
        }

        var code = await GenerateUniqueCodeAsync(cancellationToken);
        var uploadToken = UploadTokenGenerator.Generate();
        var transferFolder = Guid.CreateVersion7();

        var sharedFiles = request.Files
            .Select(file => new SharedFile
            {
                OriginalFileName = file.FileName.Trim(),
                StorageKey = $"transfers/{transferFolder:N}/{Guid.CreateVersion7():N}",
                FileSizeBytes = file.SizeBytes,
                ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? DefaultContentType
                    : file.ContentType.Trim().ToLowerInvariant()
            })
            .ToList();

        var transfer = new Transfer
        {
            UserId = userId,
            CreatorIpHash = ipHasher.Hash(ipAddress),
            UploadTokenHash = UploadTokenGenerator.Hash(uploadToken),
            Code = code,
            MaxDownloads = request.MaxDownloads!.Value,
            ExpiresAt = DateTime.UtcNow.AddMinutes(request.ExpirationMinutes!.Value),
            Status = TransferStatus.Pending,
            SharedFiles = sharedFiles
        };

        await transferRepository.AddAsync(transfer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var uploads = new List<FileUploadResponse>(sharedFiles.Count);

        foreach (var file in sharedFiles)
        {
            var uploadUrl =
                await fileStorage.CreateUploadUrlAsync(file.StorageKey, file.ContentType, cancellationToken);

            uploads.Add(new FileUploadResponse(
                FileId: file.Id,
                FileName: file.OriginalFileName,
                ContentType: file.ContentType,
                UploadUrl: uploadUrl.Url,
                UploadUrlExpiresAt: uploadUrl.ExpiresAt));
        }

        return new InitiateTransferResponse(
            TransferId: transfer.Id,
            UploadToken: uploadToken,
            Files: uploads);
    }

    public async Task<Result<CompleteTransferResponse>> CompleteAsync(
        int transferId,
        CompleteTransferRequest request,
        int? userId,
        CancellationToken cancellationToken = default)
    {
        var transfer = await transferRepository.GetByIdWithFilesAsync(transferId, cancellationToken);

        if (transfer is null || !UploadTokenGenerator.Verify(request.UploadToken, transfer.UploadTokenHash))
        {
            return TransferErrors.NotFound;
        }

        if (transfer.UserId is not null && transfer.UserId != userId)
        {
            return TransferErrors.NotFound;
        }

        if (transfer.Status == TransferStatus.Active)
        {
            return new CompleteTransferResponse(transfer.Code, transfer.ExpiresAt);
        }

        if (transfer.Status != TransferStatus.Pending)
        {
            return TransferErrors.CannotBeCompleted;
        }

        var files = transfer.SharedFiles.ToList();

        var storedFiles = await Task.WhenAll(
            files.Select(file => fileStorage.GetFileInfoAsync(file.StorageKey, cancellationToken)));

        foreach (var (file, storedFile) in files.Zip(storedFiles))
        {
            if (storedFile is null)
            {
                return TransferErrors.FileNotUploaded(file.OriginalFileName);
            }

            if (storedFile.SizeBytes != file.FileSizeBytes)
            {
                return TransferErrors.FileSizeMismatch(file.OriginalFileName, file.FileSizeBytes, storedFile.SizeBytes);
            }
        }

        var requestedDuration = transfer.ExpiresAt - transfer.CreatedAt;

        transfer.ExpiresAt = DateTime.UtcNow.Add(requestedDuration);
        transfer.Status = TransferStatus.Active;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CompleteTransferResponse(transfer.Code, transfer.ExpiresAt);
    }

    private async Task<SubscriptionTier> GetTierAsync(int? userId, CancellationToken cancellationToken)
    {
        if (userId is null)
        {
            return await subscriptionRepository.GetTierByNameAsync(SubscriptionTierNames.Guest, cancellationToken)
                   ?? throw new InvalidOperationException("The Guest subscription tier is missing.");
        }

        return await subscriptionRepository.GetActiveTierForUserAsync(userId.Value, cancellationToken)
               ?? throw new InvalidOperationException($"User {userId} has no active subscription.");
    }

    private static Error? CheckLimits(InitiateTransferRequest request, SubscriptionTier tier)
    {
        if (request.Files.Count > tier.MaxFilesPerUpload)
        {
            return TransferErrors.TooManyFiles(tier.MaxFilesPerUpload);
        }

        var maxFileSizeBytes = tier.MaxFileSizeMb * BytesPerMegabyte;

        var tooLargeFile = request.Files.FirstOrDefault(file => file.SizeBytes > maxFileSizeBytes);
        if (tooLargeFile is not null)
        {
            return TransferErrors.FileTooLarge(tooLargeFile.FileName, tier.MaxFileSizeMb);
        }

        var totalSizeBytes = request.Files.Sum(file => file.SizeBytes);
        if (totalSizeBytes > tier.MaxTransferSizeMb * BytesPerMegabyte)
        {
            return TransferErrors.TransferTooLarge(tier.MaxTransferSizeMb);
        }

        if (request.MaxDownloads > tier.MaxDownloads)
        {
            return TransferErrors.TooManyDownloads(tier.MaxDownloads);
        }

        if (request.ExpirationMinutes > tier.MaxExpirationMinutes)
        {
            return TransferErrors.ExpirationTooLong(tier.MaxExpirationMinutes);
        }

        return null;
    }

    private async Task<string> GenerateUniqueCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxCodeGenerationAttempts; attempt++)
        {
            var code = TransferCodeGenerator.Generate();

            if (!await transferRepository.ExistsByCodeAsync(code, cancellationToken))
            {
                return code;
            }
        }

        throw new InvalidOperationException("Could not generate a unique transfer code.");
    }
}
