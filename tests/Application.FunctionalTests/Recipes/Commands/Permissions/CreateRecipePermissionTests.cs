using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Domain.Enums;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands.Permissions;

using static Testing;
using static RecipeTestData;
using static Common.CookbookPermissionScenario;

public class WhenViewerCreatesRecipe : BaseTestFixture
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
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(
            new CreateRecipeCommand { CookbookId = _cookbookId, Recipe = GetSimpleCreateRecipeDto() },
            StatusCodes.Status403Forbidden);
}

public class WhenNonMemberCreatesRecipe : BaseTestFixture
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
        await AssertStatusAsync(
            new CreateRecipeCommand { CookbookId = _cookbookId, Recipe = GetSimpleCreateRecipeDto() },
            StatusCodes.Status404NotFound);
}

public class WhenContributorCreatesRecipe : BaseTestFixture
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
    public async Task ShouldCreateRecipe() =>
        Assert.That(
            await OkValueAsync<Guid>(new CreateRecipeCommand { CookbookId = _cookbookId, Recipe = GetSimpleCreateRecipeDto() }),
            Is.Not.EqualTo(Guid.Empty));
}
