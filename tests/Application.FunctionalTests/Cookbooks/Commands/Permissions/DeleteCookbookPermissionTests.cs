using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Cookbooks.Commands.DeleteCookbook;

namespace SharedCookbook.Application.FunctionalTests.Cookbooks.Commands.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenContributorDeletesCookbook : BaseTestFixture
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
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(new DeleteCookbookCommand(_cookbookId), StatusCodes.Status403Forbidden);
}

public class WhenNonMemberDeletesCookbook : BaseTestFixture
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
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(new DeleteCookbookCommand(_cookbookId), StatusCodes.Status403Forbidden);
}
