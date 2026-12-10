using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Application.Recipes.Commands.UpdateRecipe;
using SharedCookbook.Domain.Entities;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands;

using static Testing;

public class UpdateRecipeTests : BaseTestFixture
{
    [SetUp]
    public async Task SetUp()
    {
        await RunAsDefaultUserAsync();
    }

    [Test]
    public async Task ShouldRequireValidRecipeId()
    {
        var cookbookId = Guid.NewGuid();
        var command = new UpdateRecipeCommand(cookbookId, new UpdateRecipeDto{ Title = "Test Title", Id = Guid.NewGuid() });
        await AssertStatusAsync(command, StatusCodes.Status404NotFound);
    }
    
    [Test]
     public async Task ShouldUpdateRecipe() {
         var userId = GetUserId();
    
         var cookbookId = await OkValueAsync<Guid>(new CreateCookbookCommand(Title: "New Cookbook"));
   
         var recipeId = await OkValueAsync<Guid>(new CreateRecipeCommand
         {
             CookbookId = cookbookId,
             Recipe = new CreateRecipeDto { Title = "New Recipe" }
         });
         var command = new UpdateRecipeCommand(cookbookId, new UpdateRecipeDto { Title = "New Recipe Title", Id = recipeId });
    
         await SendAsync(command);
    
         var item = await FindAsync<Recipe>(recipeId);
    
         using (Assert.EnterMultipleScope())
         {
             Assert.That(item, Is.Not.Null);
             Assert.That(item!.Title, Is.EqualTo(command.Recipe.Title));
             Assert.That(item.LastModifiedBy, Is.Not.Null);
             Assert.That(item.LastModifiedBy, Is.EqualTo(userId));
             Assert.That(item.LastModified, Is.EqualTo(DateTimeOffset.Now).Within(TimeSpan.FromSeconds(10)));
         }
     }
}
