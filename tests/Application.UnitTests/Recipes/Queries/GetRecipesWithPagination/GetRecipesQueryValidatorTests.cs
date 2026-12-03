using SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;

namespace SharedCookbook.Application.UnitTests.Recipes.Queries.GetRecipesWithPagination;

public class WhenRecipePageSizeIs500
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetRecipesQueryValidator()
            .Validate(new GetRecipesQuery(Guid.NewGuid(), PageSize: 500))
            .IsValid;

    [Test]
    public void IsValid() => Assert.That(_isValid, Is.True);
}

public class WhenRecipePageSizeIs501
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetRecipesQueryValidator()
            .Validate(new GetRecipesQuery(Guid.NewGuid(), PageSize: 501))
            .IsValid;

    [Test]
    public void IsInvalid() => Assert.That(_isValid, Is.False);
}
