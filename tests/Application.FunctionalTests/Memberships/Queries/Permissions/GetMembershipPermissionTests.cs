using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Memberships.Queries.GetMembership;

namespace SharedCookbook.Application.FunctionalTests.Memberships.Queries.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenNonMemberGetsMembership : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _membershipId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        _membershipId = context.ContributorMembershipId;
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new GetMembershipQuery(_cookbookId, _membershipId), StatusCodes.Status404NotFound);
}

public class WhenOwnerGetsAnotherMembersMembership : BaseTestFixture
{
    private Guid _cookbookId;
    private Guid _membershipId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        _membershipId = context.ContributorMembershipId;
        await ActAsOwner();
    }

    [Test]
    public async Task ShouldReturnMembership() =>
        Assert.That(
            (await OkValueAsync<MembershipDto>(new GetMembershipQuery(_cookbookId, _membershipId))).Id,
            Is.EqualTo(_membershipId));
}
