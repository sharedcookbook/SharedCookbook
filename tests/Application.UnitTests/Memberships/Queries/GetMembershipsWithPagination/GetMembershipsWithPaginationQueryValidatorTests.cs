using SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

namespace SharedCookbook.Application.UnitTests.Memberships.Queries.GetMembershipsWithPagination;

public class WhenMembershipPageSizeIs500
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetMembershipsWithPaginationQueryValidator()
            .Validate(new GetMembershipsWithPaginationQuery
            {
                CookbookId = Guid.NewGuid(),
                PageSize = 500,
            })
            .IsValid;

    [Test]
    public void IsValid() => Assert.That(_isValid, Is.True);
}

public class WhenMembershipPageSizeIs501
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetMembershipsWithPaginationQueryValidator()
            .Validate(new GetMembershipsWithPaginationQuery
            {
                CookbookId = Guid.NewGuid(),
                PageSize = 501,
            })
            .IsValid;

    [Test]
    public void IsInvalid() => Assert.That(_isValid, Is.False);
}
