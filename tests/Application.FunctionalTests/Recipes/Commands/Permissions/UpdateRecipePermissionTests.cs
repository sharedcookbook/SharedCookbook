using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Recipes.Commands.UpdateRecipe;
using SharedCookbook.Domain.Entities;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands.Permissions;

using static Testing;
using static RecipeTestData;
using static Common.CookbookPermissionScenario;

public class WhenContributorUpdatesOwnRecipe : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        await ActAsContributor();
        _recipeId = await OkValueAsync<Guid>(new CreateRecipeCommand { CookbookId = context.CookbookId, Recipe = GetSimpleCreateRecipeDto() });
    }

    [Test]
    public async Task ShouldUpdateRecipe()
    {
        await SendAsync(new UpdateRecipeCommand(_cookbookId, GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")));

        var recipe = await SingleAsync<Recipe>(recipe => recipe.Id == _recipeId);

        Assert.That(recipe.Title, Is.EqualTo("Updated Title"));
    }
}

public class WhenContributorUpdatesRecipe : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        _recipeId = context.RecipeId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(
            new UpdateRecipeCommand(_cookbookId, GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")),
            StatusCodes.Status403Forbidden);
}

public class WhenNonMemberUpdatesRecipe : BaseTestFixture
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
        await AssertStatusAsync(
            new UpdateRecipeCommand(_cookbookId, GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")),
            StatusCodes.Status404NotFound);
}
