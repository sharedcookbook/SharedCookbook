using SharedCookbook.Application.Common;
using SixLabors.ImageSharp;

namespace SharedCookbook.Infrastructure.UnitTests.FileStorage;

public class WhenImageBodyIsAtTheLimit
{
    private Exception? _exception;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        var content = new StreamContent(new CountingByteStream(ImageUtilities.MaxFileSizeBytes));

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
    public void ReachesTheImageDecoder() =>
        Assert.That(_exception, Is.InstanceOf<UnknownImageFormatException>());
}
