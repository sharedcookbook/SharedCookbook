using SharedCookbook.Application.Common.Extensions;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Recipes.Commands.UpdateRecipe;
using SharedCookbook.Application.Recipes.Queries.GetRecipe;
using SharedCookbook.Tests.Shared;

namespace SharedCookbook.Application.FunctionalTests.Recipes.Commands.UpdateRecipeTest;

using static Testing;
using static RecipeTestData;

public class WhenTitleIsUpdated : BaseTestFixture
{
    private RecipeDetailedDto? _actual;
    const string UpdatedTitle = "UpdatedTitle";
    
    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        await ResetState();
        await RunAsDefaultUserAsync();
        
        var created = await CreateSimpleRecipe();

        var updateDto = GetSimpleUpdateRecipeDto(created.RecipeId, UpdatedTitle);
        
        await SendAsync(new UpdateRecipeCommand(created.CookbookId, updateDto));
        
        _actual = await OkValueAsync<RecipeDetailedDto>(new GetRecipeQuery(created.CookbookId, created.RecipeId));
    }
    
    [Test]
    public void ShouldNotBeNull() => Assert.That(_actual, Is.Not.Null);

    [Test]
    public void ShouldHaveId() => Assert.That(_actual!.Id, Is.Not.EqualTo(Guid.Empty));
    
    [Test]
    public void ShouldHaveNewTitle() => Assert.That(_actual!.Title, Is.EqualTo(expected: UpdatedTitle ));
    
    [Test]
    public void ShouldHaveSummary() => Assert.That(_actual!.Summary, Is.EqualTo(expected: Summary));
    
    [Test]
    public void ShouldHaveServings() => Assert.That(_actual!.Servings, Is.EqualTo(expected: Servings));
    
    [Test]
    public void ShouldHavePreparationTimeInMinutes()
        => Assert.That(_actual!.PreparationTimeInMinutes, Is.EqualTo(expected: PreparationTimeInMinutes));
    
    [Test]
    public void ShouldHaveCookingTimeInMinutes()
        => Assert.That(_actual!.CookingTimeInMinutes, Is.EqualTo(expected: CookingTimeInMinutes));
    
    [Test]
    public void ShouldHaveBakingTimeInMinutes()
        => Assert.That(_actual!.BakingTimeInMinutes, Is.EqualTo(BakingTimeInMinutes));

    [Test]
    public void ShouldHaveIngredientSection()
    {
        Assert.That(_actual!.IngredientSections, Has.Count.EqualTo(expected: 1));
    }
    
    [Test]
    public void ShouldHaveIngredients()
    {
        Assert.That(_actual!.IngredientSections.First().Ingredients, Has.Count.EqualTo(expected: 1));
    }

    [Test]
    public void ShouldHaveIngredientName()
        => Assert.That(_actual!.IngredientSections.First().Ingredients[0].Name, Is.EqualTo(expected: IngredientName));

    [Test]
    public void ShouldHaveIngredientOrdinal()
        => Assert.That(_actual!.IngredientSections.First().Ingredients[0].Ordinal, Is.EqualTo(expected: IngredientOrdinal));

    [Test]
    public void ShouldHaveIngredientOptional()
        => Assert.That(_actual!.IngredientSections.First().Ingredients[0].Optional, Is.EqualTo(expected: IngredientOptional));

    [Test]
    public void ShouldHaveDirections()
        => Assert.That(_actual!.Directions, Has.Count.EqualTo(expected: 1));
    
    [Test]
    public void ShouldHaveDirectionText()
        => Assert.That(_actual!.Directions.First().Text, Is.EqualTo(expected: DirectionText));
    
    [Test]
    public void ShouldHaveDirectionOrdinal()
        => Assert.That(_actual!.Directions.First().Ordinal, Is.EqualTo(expected: DirectionOrdinal));

    [Test]
    public void ShouldHaveImages()
        => Assert.That(_actual!.Images, Has.Count.EqualTo(expected: 1));

    [Test]
    public void ShouldHaveFullImageName()
    {
        var expected = ImageName.EnsurePrefixUrl(GetImageBaseUrl());
        
        Assert.That(_actual!.Images.First().Name, Is.EqualTo(expected));
    }
    
    [Test]
    public void ShouldHaveImageOrdinal()
        => Assert.That(_actual!.Images.First().Ordinal, Is.EqualTo(expected: ImageOrdinal));
}
