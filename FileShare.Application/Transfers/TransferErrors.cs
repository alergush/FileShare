using FileShare.Domain.Common;

namespace FileShare.Application.Transfers;

public static class TransferErrors
{
    public static Error TooManyFiles(int maxFiles) => Error.Validation(
        "transfers.too_many_files",
        $"Your plan allows at most {maxFiles} files per transfer.");

    public static Error FileTooLarge(string fileName, int maxFileSizeMb) => Error.Validation(
        "transfers.file_too_large",
        $"File '{fileName}' exceeds the maximum file size of {maxFileSizeMb} MB allowed by your plan.");

    public static Error TransferTooLarge(int maxTransferSizeMb) => Error.Validation(
        "transfers.transfer_too_large",
        $"The total size of the transfer exceeds the {maxTransferSizeMb} MB allowed by your plan.");

    public static Error TooManyDownloads(int maxDownloads) => Error.Validation(
        "transfers.too_many_downloads",
        $"Your plan allows at most {maxDownloads} downloads per transfer.");

    public static Error ExpirationTooLong(int maxExpirationMinutes) => Error.Validation(
        "transfers.expiration_too_long",
        $"Your plan allows an expiration of at most {maxExpirationMinutes} minutes.");
}
