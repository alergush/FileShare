namespace FileShare.Application.Abstractions.Storage;

public interface IFileStorage
{
    /// <summary>Creates a time-limited URL the client can use to upload (PUT) a file under <paramref name="key"/>.</summary>
    Task<PresignedUrl> CreateUploadUrlAsync(
        string key,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>Creates a time-limited URL to download the file; the browser saves it as <paramref name="fileName"/>.</summary>
    Task<PresignedUrl> CreateDownloadUrlAsync(
        string key,
        string fileName,
        CancellationToken cancellationToken = default);

    /// <summary>Returns information about a stored file, or <c>null</c> if it does not exist.</summary>
    Task<StoredFileInfo?> GetFileInfoAsync(
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes the file. Deleting a file that does not exist is not an error.</summary>
    Task DeleteAsync(
        string key,
        CancellationToken cancellationToken = default);
}
