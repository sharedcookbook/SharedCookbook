using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Cookbooks.Commands.UpdateCookbook;

namespace SharedCookbook.Application.FunctionalTests.Cookbooks.Commands.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenContributorUpdatesCookbook : BaseTestFixture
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
        await AssertStatusAsync(
            new UpdateCookbookCommand(_cookbookId, Title: "Updated Title"),
            StatusCodes.Status403Forbidden);
}

public class WhenNonMemberUpdatesCookbook : BaseTestFixture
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
        await AssertStatusAsync(
            new UpdateCookbookCommand(_cookbookId, Title: "Updated Title"),
            StatusCodes.Status403Forbidden);
}
