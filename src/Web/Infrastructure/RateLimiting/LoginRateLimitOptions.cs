namespace SharedCookbook.Web.Infrastructure.RateLimiting;

public sealed class LoginRateLimitOptions
{
    public const string SectionName = "LoginRateLimit";

    public int PermitLimit { get; init; } = 10;

    public int WindowMinutes { get; init; } = 5;
}
