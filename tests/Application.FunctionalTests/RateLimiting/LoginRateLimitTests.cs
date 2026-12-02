using System.Net;

namespace SharedCookbook.Application.FunctionalTests.RateLimiting;

internal static class LoginRateLimitTestClient
{
    private const string LoginPath = "/api/Users/login";

    internal static Task<HttpResponseMessage> LoginAsync(HttpClient client, string clientIp)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, LoginPath)
        {
            Content = JsonContent.Create(new { email = "nobody@test.local", password = "incorrect-password" }),
        };
        request.Headers.Add("X-Forwarded-For", clientIp);

        return client.SendAsync(request);
    }
}

[NonParallelizable]
public class WhenClientIsWithinLoginLimit
{
    private const string ClientIp = "203.0.113.40";
    private HttpClient _client = null!;
    private HttpResponseMessage _response = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        _client = RateLimitFixture.Factory.CreateClient();
        _response = await LoginRateLimitTestClient.LoginAsync(_client, ClientIp);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _response.Dispose();
        _client.Dispose();
    }

    [Test]
    public void FirstRequest_IsNotRateLimited() =>
        Assert.That(_response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
}

[NonParallelizable]
public class WhenClientExceedsLoginLimit
{
    private const string ClientIp = "203.0.113.50";
    private HttpClient _client = null!;
    private HttpResponseMessage _lastResponse = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        _client = RateLimitFixture.Factory.CreateClient();

        for (var i = 0; i < RateLimitWebApplicationFactory.TestDailyLimit; i++)
        {
            (await LoginRateLimitTestClient.LoginAsync(_client, ClientIp)).Dispose();
        }

        _lastResponse = await LoginRateLimitTestClient.LoginAsync(_client, ClientIp);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _lastResponse.Dispose();
        _client.Dispose();
    }

    [Test]
    public void RequestOverLimit_ReturnsTooManyRequests() =>
        Assert.That(_lastResponse.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
}

[NonParallelizable]
public class WhenAnotherClientHasIndependentLoginLimit
{
    private const string ExhaustedClientIp = "203.0.113.60";
    private const string OtherClientIp = "203.0.113.61";
    private HttpClient _client = null!;
    private HttpResponseMessage _otherClientResponse = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        _client = RateLimitFixture.Factory.CreateClient();

        for (var i = 0; i < RateLimitWebApplicationFactory.TestDailyLimit; i++)
        {
            (await LoginRateLimitTestClient.LoginAsync(_client, ExhaustedClientIp)).Dispose();
        }

        _otherClientResponse = await LoginRateLimitTestClient.LoginAsync(_client, OtherClientIp);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _otherClientResponse.Dispose();
        _client.Dispose();
    }

    [Test]
    public void OtherClientFirstRequest_IsNotRateLimited() =>
        Assert.That(_otherClientResponse.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
}
