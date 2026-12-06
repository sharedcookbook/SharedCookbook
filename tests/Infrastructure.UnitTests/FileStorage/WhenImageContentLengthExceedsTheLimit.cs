using SharedCookbook.Application.Common;

namespace SharedCookbook.Infrastructure.UnitTests.FileStorage;

public class WhenImageContentLengthExceedsTheLimit
{
    private Exception? _exception;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        var content = new StreamContent(new UnreadableStream());
        content.Headers.ContentLength = ImageUtilities.MaxFileSizeBytes + 1;

        try
        {
            await ImageDownloadTestSupport.Uploader(content).UploadImageFromUrl(ImageDownloadTestSupport.ImageUrl);
        }
        catch (Exception exception)
        {
            _exception = exception;
        }
    }

    [Test]
    public void DownloadFails() =>
        Assert.That((_exception as HttpRequestException)?.HttpRequestError, Is.EqualTo(HttpRequestError.ConfigurationLimitExceeded));
}
