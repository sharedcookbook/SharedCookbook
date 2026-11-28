using SharedCookbook.Application.Common.Mappings;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Domain.ValueObjects;

namespace SharedCookbook.Application.UnitTests.Common.Mappings.RecipeDirectionMappingTests;

public class ToEntitiesTests
{
    private const int ExpectedOrdinal = 2;
    private const string ExpectedText = "TestDirectionText";
    private const string ExpectedImage = "TestDirectionImage";
    private const string ImageBaseUrl = "https://example.com/images/";

    private RecipeDirection _actual = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var sut = new List<RecipeDirectionDto>
        {
            new() { Text = ExpectedText, Ordinal = ExpectedOrdinal, Image = ImageBaseUrl + ExpectedImage }
        };

        _actual = sut.ToEntities(ImageBaseUrl).Single();
    }

    [Test]
    public void MapsText() => Assert.That(_actual.Text, Is.EqualTo(ExpectedText));

    [Test]
    public void MapsOrdinal() => Assert.That(_actual.Ordinal, Is.EqualTo(ExpectedOrdinal));

    [Test]
    public void MapsImageWithBaseUrlStripped() => Assert.That(_actual.Image, Is.EqualTo(ExpectedImage));

    [Test]
    public void EmptyCollectionReturnsEmpty()
    {
        var actual = new List<RecipeDirectionDto>().ToEntities(ImageBaseUrl);

        Assert.That(actual, Is.Empty);
    }
}

