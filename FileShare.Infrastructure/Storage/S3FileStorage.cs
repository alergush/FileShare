using System.Net;
using System.Net.Http.Headers;

using Amazon.S3;
using Amazon.S3.Model;

using FileShare.Application.Abstractions.Storage;

using Microsoft.Extensions.Options;

namespace FileShare.Infrastructure.Storage;

public sealed class S3FileStorage(IAmazonS3 s3Client, IOptions<S3Options> options) : IFileStorage
{
    private readonly S3Options _options = options.Value;

    private readonly Protocol _protocol =
        new Uri(options.Value.ServiceUrl).Scheme == Uri.UriSchemeHttp ? Protocol.HTTP : Protocol.HTTPS;

    public async Task<PresignedUrl> CreateUploadUrlAsync(
        string key,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_options.UploadUrlExpirationMinutes);

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            Verb = HttpVerb.PUT,
            ContentType = contentType,
            Expires = expiresAt,
            Protocol = _protocol
        };

        var url = await s3Client.GetPreSignedURLAsync(request);

        return new PresignedUrl(url, expiresAt);
    }

    public async Task<PresignedUrl> CreateDownloadUrlAsync(
        string key,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_options.DownloadUrlExpirationMinutes);

        var contentDisposition = new ContentDispositionHeaderValue("attachment") { FileNameStar = fileName };

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = expiresAt,
            Protocol = _protocol,
            ResponseHeaderOverrides = new ResponseHeaderOverrides
            {
                ContentDisposition = contentDisposition.ToString()
            }
        };

        var url = await s3Client.GetPreSignedURLAsync(request);

        return new PresignedUrl(url, expiresAt);
    }

    public async Task<StoredFileInfo?> GetFileInfoAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var metadata = await s3Client.GetObjectMetadataAsync(_options.BucketName, key, cancellationToken);

            return new StoredFileInfo(metadata.ContentLength);
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task DeleteAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        await s3Client.DeleteObjectAsync(_options.BucketName, key, cancellationToken);
    }
}
