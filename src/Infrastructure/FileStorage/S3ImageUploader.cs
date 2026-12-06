using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Common;
using SharedCookbook.Application.Common.Extensions;
using SharedCookbook.Application.Common.Exceptions;
using SharedCookbook.Application.Common.Interfaces;
using SharedCookbook.Application.Images.Commands.CreateImages;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace SharedCookbook.Infrastructure.FileStorage;

// TODO refactoring and better DI, throwing, and logging needed here
public class S3ImageUploader(IOptions<ImageUploadOptions> storage, IHttpClientFactory clientFactory) : IImageUploader
{
    public async Task<string[]> UploadFiles(IFormFileCollection files, CancellationToken ct = default)
    {
        using var client = GetS3Client();
        using var transferUtility = new TransferUtility(client);

        var keys = new string[files.Count];
        for (int i = 0; i < files.Count; i++)
        {
            ct.ThrowIfCancellationRequested();

            await using var stream = files[i].OpenReadStream();
            await using var image = await ProcessAsync(stream, square: false, ct);

            string key = ImageUtilities.GetUniqueFileName(image.Extension);
            await transferUtility.UploadAsync(new TransferUtilityUploadRequest
            {
                InputStream = image.Stream,
                Key = key,
                BucketName = storage.Value.BucketName,
                CannedACL = S3CannedACL.PublicRead,
                ContentType = image.ContentType
            }, ct);
            keys[i] = key.EnsurePrefixUrl(storage.Value.ImageBaseUrl);
        }

        return keys;
    }

    public async Task<string> UploadImageFromUrl(string url, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(url)) throw new InvalidImageUrlException();

        await using var stream = await DownloadImageFromUrl(url, ct)
            ?? throw new ImageDownloadFailedException(url);
        await using var img = await ProcessAsync(stream, square: true, ct);

        using var client = GetS3Client();
        using var transferUtility = new TransferUtility(client);

        var key = ImageUtilities.GetUniqueFileName(img.Extension);
        await transferUtility.UploadAsync(new TransferUtilityUploadRequest
        {
            InputStream = img.Stream,
            Key = key,
            BucketName = storage.Value.BucketName,
            CannedACL = S3CannedACL.PublicRead,
            ContentType = img.ContentType
        }, ct);

        return key.EnsurePrefixUrl(storage.Value.ImageBaseUrl);
    }

    private AmazonS3Client GetS3Client() => new(GetCredentials(), RegionEndpoint.USEast2);

    private BasicAWSCredentials GetCredentials() => new(storage.Value.AwsAccessKeyId, storage.Value.AwsSecretAccessKey);

    /// <summary>
    /// User uploads keep the aspect the app already cropped (cookbook covers are 3:4,
    /// recipe photos are square). URL imports are center-cropped to a square because
    /// those photos were not framed by the user.
    /// </summary>
    private static async Task<ProcessedImage> ProcessAsync(
        Stream input,
        bool square,
        CancellationToken ct = default)
    {
        const int maxEdge = 1024;
        const string outputFormat = "webp"; // "webp" | "jpeg" | "png"
        const int quality = 80; // 1..100

        input.Position = 0;
        using var image = await Image.LoadAsync(input, ct);

        image.Mutate(operation: context =>
        {
            context.AutoOrient();
            context.Resize(new ResizeOptions
            {
                Mode = square ? ResizeMode.Crop : ResizeMode.Max,
                Position = AnchorPositionMode.Center,
                Size = new Size(width: maxEdge, height: maxEdge)
            });
        });

        var output = new MemoryStream();
        string ext;
        string contentType;

        switch (outputFormat.ToLowerInvariant())
        {
            case "jpeg":
            case "jpg":
                await image.SaveAsync(output, new JpegEncoder { Quality = quality }, ct);
                ext = ".jpg";
                contentType = "image/jpeg";
                break;
            case "png":
                await image.SaveAsPngAsync(output, ct);
                ext = ".png";
                contentType = "image/png";
                break;
            default: // webp
                await image.SaveAsync(output,
                    new WebpEncoder { Quality = quality, FileFormat = WebpFileFormatType.Lossy }, ct);
                ext = ".webp";
                contentType = "image/webp";
                break;
        }

        output.Position = 0;
        return new ProcessedImage { Stream = output, Extension = ext, ContentType = contentType };
    }
    
    private async Task<Stream?> DownloadImageFromUrl(string imageUrl, CancellationToken ct = default)
    {
        var httpClient = clientFactory.CreateClient();
        httpClient.MaxResponseContentBufferSize = ImageUtilities.MaxFileSizeBytes;

        using var response = await httpClient.GetAsync(imageUrl, ct);
        if (DownloadFailed(response))
            return null;

        // The response stream dies with the response, and it is not seekable.
        // Copy the bytes out so ImageSharp can rewind and read them after this method returns.
        var copy = new MemoryStream();
        try { await response.Content.CopyToAsync(copy, ct); }
        catch
        {
            await copy.DisposeAsync();
            throw;
        }

        copy.Position = 0;
        return copy;
    }

    private static bool DownloadFailed(HttpResponseMessage? response) => response is { IsSuccessStatusCode: false };
}
