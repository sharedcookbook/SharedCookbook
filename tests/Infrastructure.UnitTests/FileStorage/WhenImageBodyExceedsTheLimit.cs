using SharedCookbook.Application.Common;

namespace SharedCookbook.Infrastructure.UnitTests.FileStorage;

public class WhenImageBodyExceedsTheLimit
{
    private Exception? _exception;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        var content = new StreamContent(new CountingByteStream(ImageUtilities.MaxFileSizeBytes + 1));
        content.Headers.ContentLength = 1;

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
