using SharedCookbook.Application.Common.Mappings;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Domain.ValueObjects;

namespace SharedCookbook.Application.UnitTests.Common.Mappings.RecipeIngredientMappingTests;

public class ToEntitiesTests
{
    private const int ExpectedOrdinal = 2;
    private const string ExpectedName = "TestIngredientName";
    private const bool ExpectedOptional = true;

    private RecipeIngredient _actual = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var sut = new List<RecipeIngredientDto>
        {
            new() { Name = ExpectedName, Ordinal = ExpectedOrdinal, Optional = ExpectedOptional }
        };

        _actual = sut.ToEntities().Single();
    }

    [Test]
    public void MapsName() => Assert.That(_actual.Name, Is.EqualTo(ExpectedName));

    [Test]
    public void MapsOrdinal() => Assert.That(_actual.Ordinal, Is.EqualTo(ExpectedOrdinal));

    [Test]
    public void MapsOptional() => Assert.That(_actual.Optional, Is.EqualTo(ExpectedOptional));
    
    [Test]
    public void EmptyCollectionReturnsEmpty()
    {
        var actual = new List<RecipeIngredientDto>().ToEntities();

        Assert.That(actual, Is.Empty);
    }
}
