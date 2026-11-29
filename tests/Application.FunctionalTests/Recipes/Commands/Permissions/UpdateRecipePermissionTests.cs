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
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        await ActAsContributor();
        _recipeId = await OkValueAsync<Guid>(new CreateRecipeCommand { Recipe = GetSimpleCreateRecipeDto(context.CookbookId) });
    }

    [Test]
    public async Task ShouldUpdateRecipe()
    {
        await SendAsync(new UpdateRecipeCommand(GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")));

        var recipe = await SingleAsync<Recipe>(recipe => recipe.Id == _recipeId);

        Assert.That(recipe.Title, Is.EqualTo("Updated Title"));
    }
}

public class WhenContributorUpdatesRecipe : BaseTestFixture
{
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _recipeId = context.RecipeId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(
            new UpdateRecipeCommand(GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")),
            StatusCodes.Status403Forbidden);
}

public class WhenNonMemberUpdatesRecipe : BaseTestFixture
{
    private Guid _recipeId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _recipeId = context.RecipeId;
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldThrowForbiddenAccessException() =>
        await AssertStatusAsync(
            new UpdateRecipeCommand(GetSimpleUpdateRecipeDto(_recipeId, title: "Updated Title")),
            StatusCodes.Status403Forbidden);
}
