namespace SharedCookbook.Application.Subscriptions;

public sealed class RevenueCatWebhookOptions
{
    public const string SectionName = "RevenueCat";

    /// <summary>
    /// Shared secret configured in the RevenueCat dashboard (Webhooks → Authorization header value).
    /// An empty value rejects every webhook.
    /// </summary>
    public string SharedSecret { get; set; } = string.Empty;
}
