using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Application.Recipes.Commands.DeleteRecipe;
using SharedCookbook.Domain.Entities;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands;

using static Testing;
using static RecipeTestData;

public class DeleteRecipeTests : BaseTestFixture
{
    [SetUp]
    public async Task SetUp()
    {
        await RunAsDefaultUserAsync();
    }

    [Test]
    public async Task ShouldRequireValidRecipeId()
    {
        var command = new DeleteRecipeCommand(CookbookId: Guid.NewGuid(), Id: Guid.NewGuid());

        await AssertStatusAsync(command, StatusCodes.Status404NotFound);
    }

    [Test]
    public async Task ShouldDeleteRecipe()
    {
        var cookbookId = await OkValueAsync<Guid>(new CreateCookbookCommand(Title: "Test Cookbook Title"));

        var itemId = await OkValueAsync<Guid>(new CreateRecipeCommand
        {
            CookbookId = cookbookId,
            Recipe = GetSimpleCreateRecipeDto()
        });

        await SendAsync(new DeleteRecipeCommand(cookbookId, itemId));

        var item = await FindAsync<Recipe>(itemId);

        Assert.That(item, Is.Null);
    }
}
