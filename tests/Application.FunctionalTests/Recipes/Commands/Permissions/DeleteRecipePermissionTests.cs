using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Recipes.Commands.DeleteRecipe;
using SharedCookbook.Domain.Entities;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands.Permissions;

using static Testing;
using static RecipeTestData;
using static Common.CookbookPermissionScenario;

public class WhenContributorDeletesOwnRecipe : BaseTestFixture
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
    public async Task ShouldDeleteRecipe()
    {
        await SendAsync(new DeleteRecipeCommand(_cookbookId, _recipeId));

        var recipe = await FindAsync<Recipe>(_recipeId);

        Assert.That(recipe, Is.Null);
    }
}

public class WhenContributorDeletesRecipe : BaseTestFixture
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
        await AssertStatusAsync(new DeleteRecipeCommand(_cookbookId, _recipeId), StatusCodes.Status403Forbidden);
}

public class WhenNonMemberDeletesRecipe : BaseTestFixture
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
        await AssertStatusAsync(new DeleteRecipeCommand(_cookbookId, _recipeId), StatusCodes.Status404NotFound);
}

public class WhenMemberDeletesRecipeInAnotherCookbook : BaseTestFixture
{
    [Test]
    public async Task ShouldReturnNotFound()
    {
        var context = await CreateWithContributor();
        await ActAsOwner();
        var otherCookbookId = await OkValueAsync<Guid>(new CreateCookbookCommand(Title: "Other cookbook"));
        var otherRecipeId = await OkValueAsync<Guid>(new CreateRecipeCommand
        {
            CookbookId = otherCookbookId,
            Recipe = GetSimpleCreateRecipeDto(),
        });

        await ActAsContributor();

        await AssertStatusAsync(
            new DeleteRecipeCommand(context.CookbookId, otherRecipeId),
            StatusCodes.Status404NotFound);
    }
}
