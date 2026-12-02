using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;
using SharedCookbook.Domain.Enums;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Queries.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenNonMemberListsRecipes : BaseTestFixture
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
        await AssertStatusAsync(new GetRecipesQuery(_cookbookId), StatusCodes.Status404NotFound);
}

public class WhenViewerListsRecipes : BaseTestFixture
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
    public async Task ShouldIncludeTheRecipe() =>
        Assert.That(
            (await OkValueAsync<PaginatedList<RecipeBriefDto>>(new GetRecipesQuery(_cookbookId))).Items
                .Select(recipe => recipe.Id),
            Does.Contain(_recipeId));
}
