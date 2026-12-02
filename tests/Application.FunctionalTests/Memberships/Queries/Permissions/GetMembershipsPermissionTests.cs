using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Contracts;
using SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

namespace SharedCookbook.Application.FunctionalTests.Memberships.Queries.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenNonMemberListsMemberships : BaseTestFixture
{
    private Guid _cookbookId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(
            new GetMembershipsWithPaginationQuery { CookbookId = _cookbookId },
            StatusCodes.Status404NotFound);
}

public class WhenMemberListsMemberships : BaseTestFixture
{
    private Guid _cookbookId;

    [SetUp]
    public async Task SetUp()
    {
        var context = await CreateWithContributor();
        _cookbookId = context.CookbookId;
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldReturnBothMembers() =>
        Assert.That(
            (await OkValueAsync<PaginatedList<MembershipDto>>(
                new GetMembershipsWithPaginationQuery { CookbookId = _cookbookId })).TotalCount,
            Is.EqualTo(2));
}
