using Microsoft.Extensions.Logging;
using SharedCookbook.Application.Common.Behaviours;
using SharedCookbook.Application.Common.Interfaces;
using SharedCookbook.Application.Users.Commands.ExternalLogin;

namespace SharedCookbook.Application.UnitTests.Common.Behaviours;

public class WhenRequestContainsAToken
{
    private const string Token = "social-login-token";

    private CapturingLogger<ExternalLoginCommand> _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _logger = new CapturingLogger<ExternalLoginCommand>();
    }

    [Test]
    public async Task ShouldRedactTheToken()
    {
        var behaviour = new LoggingBehaviour<ExternalLoginCommand>(
            _logger,
            new Mock<IUser>().Object,
            new Mock<IIdentityService>().Object);

        await behaviour.Process(new ExternalLoginCommand(ExternalLoginProvider.Google, Token));

        Assert.That(_logger.LoggedRequest["Token"], Is.EqualTo(RequestLog.Redacted));
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public IReadOnlyDictionary<string, object?> LoggedRequest { get; private set; } =
            new Dictionary<string, object?>();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var values = (IReadOnlyList<KeyValuePair<string, object?>>)(object)state!;
            var request = values.Single(pair => pair.Key.Contains("Request", StringComparison.Ordinal)).Value;
            LoggedRequest = (IReadOnlyDictionary<string, object?>)request!;
        }
    }
}
