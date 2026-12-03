using SharedCookbook.Application.Cookbooks.Queries.GetCookbooksWithPagination;

namespace SharedCookbook.Application.UnitTests.Cookbooks.Queries.GetCookbooksWithPagination;

public class WhenCookbookPageSizeIs500
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetCookbooksWithPaginationQueryValidator()
            .Validate(new GetCookbooksWithPaginationQuery(PageSize: 500))
            .IsValid;

    [Test]
    public void IsValid() => Assert.That(_isValid, Is.True);
}

public class WhenCookbookPageSizeIs501
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetCookbooksWithPaginationQueryValidator()
            .Validate(new GetCookbooksWithPaginationQuery(PageSize: 501))
            .IsValid;

    [Test]
    public void IsInvalid() => Assert.That(_isValid, Is.False);
}
