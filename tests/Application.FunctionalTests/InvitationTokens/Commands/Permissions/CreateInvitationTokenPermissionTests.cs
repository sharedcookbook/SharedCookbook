using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.InvitationTokens.Commands.CreateInvitationToken;
using SharedCookbook.Domain.Enums;

namespace SharedCookbook.Application.FunctionalTests.InvitationTokens.Commands.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenViewerCreatesInvitationToken : BaseTestFixture
{
    private Guid _cookbookId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor(MembershipTier.Viewer);
        _cookbookId = context.CookbookId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldForbid() =>
        await AssertStatusAsync(new CreateInvitationTokenCommand(_cookbookId), StatusCodes.Status403Forbidden);
}

public class WhenNonMemberCreatesInvitationToken : BaseTestFixture
{
    private Guid _cookbookId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new CreateInvitationTokenCommand(_cookbookId), StatusCodes.Status404NotFound);
}

public class WhenContributorCreatesInvitationToken : BaseTestFixture
{
    private Guid _cookbookId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldReturnToken()
    {
        var link = await OkValueAsync<InvitationTokenDto>(new CreateInvitationTokenCommand(_cookbookId));

        Assert.That(link.Token, Is.Not.Empty);
    }
}
