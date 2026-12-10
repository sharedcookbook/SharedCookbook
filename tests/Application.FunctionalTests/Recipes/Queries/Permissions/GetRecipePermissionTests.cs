using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Recipes.Queries.GetRecipe;
using SharedCookbook.Domain.Enums;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Queries.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenNonMemberGetsRecipe : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        _recipeId = context.RecipeId;
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new GetRecipeQuery(_cookbookId, _recipeId), StatusCodes.Status404NotFound);
}

public class WhenViewerGetsRecipe : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor(MembershipTier.Viewer);
        _cookbookId = context.CookbookId;
        _recipeId = context.RecipeId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldReturnRecipe() =>
        Assert.That(
            (await OkValueAsync<RecipeDetailedDto>(new GetRecipeQuery(_cookbookId, _recipeId))).Id,
            Is.EqualTo(_recipeId));
}
