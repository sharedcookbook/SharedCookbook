using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Common.Interfaces;
using SharedCookbook.Application.Subscriptions;
using SharedCookbook.Application.Subscriptions.Commands.ProcessRevenueCatWebhook;

namespace SharedCookbook.Application.UnitTests.Subscriptions.Commands;

public class WhenSharedSecretIsMissing
{
    private const string ExpectedSecret = "";

    [Test]
    public async Task ShouldRejectTheWebhook()
    {
        var handler = CreateHandler(ExpectedSecret);

        var result = await handler.Handle(
            new ProcessRevenueCatWebhookCommand("any-header", Payload: null),
            CancellationToken.None);

        Assert.That(result.Status, Is.EqualTo(ProcessRevenueCatWebhookStatus.Unauthorized));
    }

    private static ProcessRevenueCatWebhookCommandHandler CreateHandler(string sharedSecret) =>
        new(
            Options.Create(new RevenueCatWebhookOptions { SharedSecret = sharedSecret }),
            new Mock<IIdentityService>().Object,
            new Mock<ILogger<ProcessRevenueCatWebhookCommandHandler>>().Object);
}

public class WhenSharedSecretDoesNotMatch
{
    private const string ConfiguredSecret = "revenuecat-secret";

    [Test]
    public async Task ShouldRejectTheWebhook()
    {
        var handler = new ProcessRevenueCatWebhookCommandHandler(
            Options.Create(new RevenueCatWebhookOptions { SharedSecret = ConfiguredSecret }),
            new Mock<IIdentityService>().Object,
            new Mock<ILogger<ProcessRevenueCatWebhookCommandHandler>>().Object);

        var result = await handler.Handle(
            new ProcessRevenueCatWebhookCommand("other-secret", Payload: null),
            CancellationToken.None);

        Assert.That(result.Status, Is.EqualTo(ProcessRevenueCatWebhookStatus.Unauthorized));
    }
}
