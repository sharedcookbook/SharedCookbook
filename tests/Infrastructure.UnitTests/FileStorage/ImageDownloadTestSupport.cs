using System.Net;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;
using SharedCookbook.Infrastructure.FileStorage;

namespace SharedCookbook.Infrastructure.UnitTests.FileStorage;

internal static class ImageDownloadTestSupport
{
    internal const string ImageUrl = "https://example.com/photo.jpg";

    internal static S3ImageUploader Uploader(HttpContent content)
    {
        var handler = new StubHandler(content);
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(http => http.CreateClient(It.IsAny<string>())).Returns(new HttpClient(handler));

        return new S3ImageUploader(Options.Create(new ImageUploadOptions
        {
            BucketName = "bucket",
            AwsAccessKeyId = "key",
            AwsSecretAccessKey = "secret",
            Region = "us-east-2",
            ToolkitArtifactGuid = "guid",
        }), factory.Object);
    }

    private sealed class StubHandler(HttpContent content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
    }
}

internal sealed class UnreadableStream : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new InvalidOperationException("Body was read.");
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException("Body was read.");
}

internal sealed class CountingByteStream(long length) : Stream
{
    private long _remaining = length;

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => Read(count);
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(Read(buffer.Length));

    private int Read(int count)
    {
        if (_remaining == 0) return 0;
        var read = (int)Math.Min(count, _remaining);
        _remaining -= read;
        return read;
    }
}
