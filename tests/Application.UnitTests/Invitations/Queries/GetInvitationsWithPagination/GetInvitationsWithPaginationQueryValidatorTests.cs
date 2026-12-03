using SharedCookbook.Application.Invitations.Queries.GetInvitationsWithPagination;

namespace SharedCookbook.Application.UnitTests.Invitations.Queries.GetInvitationsWithPagination;

public class WhenInvitationPageSizeIs500
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetInvitationsWithPaginationQueryValidator()
            .Validate(new GetInvitationsWithPaginationQuery(PageSize: 500))
            .IsValid;

    [Test]
    public void IsValid() => Assert.That(_isValid, Is.True);
}

public class WhenInvitationPageSizeIs501
{
    private bool _isValid;

    [OneTimeSetUp]
    public void OneTimeSetup() =>
        _isValid = new GetInvitationsWithPaginationQueryValidator()
            .Validate(new GetInvitationsWithPaginationQuery(PageSize: 501))
            .IsValid;

    [Test]
    public void IsInvalid() => Assert.That(_isValid, Is.False);
}
