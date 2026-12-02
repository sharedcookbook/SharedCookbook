using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace SharedCookbook.Web.Infrastructure.RateLimiting;

/// <summary>
/// Applied to the Identity API group and external login. Email-sending routes and
/// login routes use separate windows. Every other route passes through.
/// </summary>
internal sealed class IdentityRateLimiterPolicy(
    ILogger<IdentityRateLimiterPolicy> logger,
    IOptions<AccountEmailRateLimitOptions> emailOptions,
    IOptions<LoginRateLimitOptions> loginOptions)
    : IRateLimiterPolicy<string>
{
    private static readonly string[] EmailSendingPathSuffixes =
    [
        "/register",
        "/resendConfirmationEmail",
        "/forgotPassword",
    ];

    private static readonly string[] LoginPathSuffixes =
    [
        "/login",
        "/refresh",
        "/login-external",
    ];

    public RateLimitPartition<string> GetPartition(HttpContext httpContext)
    {
        string path = httpContext.Request.Path.Value ?? string.Empty;

        if (Matches(path, EmailSendingPathSuffixes))
            return Window(httpContext, "account-email", emailOptions.Value.PermitLimit, emailOptions.Value.WindowMinutes);

        if (Matches(path, LoginPathSuffixes))
            return Window(httpContext, "login", loginOptions.Value.PermitLimit, loginOptions.Value.WindowMinutes);

        return RateLimitPartition.GetNoLimiter(string.Empty);
    }

    public Func<OnRejectedContext, CancellationToken, ValueTask> OnRejected => async (context, ct) =>
    {
        logger.LogWarning(
            "Client {ClientKey} reached an identity rate limit on {Path}",
            RateLimitPartitionKeys.GetClientKey(context.HttpContext),
            context.HttpContext.Request.Path);

        await RateLimiterRejectionHandler.RejectAsync(context, ct);
    };

    private static bool Matches(string path, string[] suffixes) =>
        suffixes.Any(suffix => path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

    private static RateLimitPartition<string> Window(
        HttpContext httpContext,
        string name,
        int permitLimit,
        int windowMinutes) =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"{name}:{RateLimitPartitionKeys.GetClientKey(httpContext)}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(windowMinutes),
            });
}
