using SharedCookbook.Domain.ValueObjects;

namespace SharedCookbook.Domain.UnitTests.ValueObjects;

public class WhenRecipeValuesMatch
{
    [Test]
    public void DirectionsWithTheSameValuesAreEqual()
    {
        var left = new RecipeDirection { Text = "Mix", Ordinal = 1, Image = "step.jpg" };
        var right = new RecipeDirection { Text = "Mix", Ordinal = 1, Image = "step.jpg" };

        Assert.That(left, Is.EqualTo(right));
    }

    [Test]
    public void DirectionsWithADifferentOrdinalAreNotEqual()
    {
        var left = new RecipeDirection { Text = "Mix", Ordinal = 1 };
        var right = new RecipeDirection { Text = "Mix", Ordinal = 2 };

        Assert.That(left, Is.Not.EqualTo(right));
    }

    [Test]
    public void SectionsCompareTheirIngredientsByValue()
    {
        var left = Section();
        var right = Section();

        Assert.That(left, Is.EqualTo(right));
    }

    [Test]
    public void SectionsWithIngredientsInADifferentOrderAreNotEqual()
    {
        var left = Section();
        var right = new IngredientSection
        {
            Title = "Sauce",
            Ordinal = 1,
            Ingredients =
            [
                new RecipeIngredient { Name = "Flour", Ordinal = 2, Optional = true },
                new RecipeIngredient { Name = "Butter", Ordinal = 1, Optional = false }
            ]
        };

        Assert.That(left, Is.Not.EqualTo(right));
    }

    private static IngredientSection Section() => new()
    {
        Title = "Sauce",
        Ordinal = 1,
        Ingredients =
        [
            new RecipeIngredient { Name = "Butter", Ordinal = 1, Optional = false },
            new RecipeIngredient { Name = "Flour", Ordinal = 2, Optional = true }
        ]
    };
}
