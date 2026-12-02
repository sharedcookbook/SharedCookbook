using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Invitations.Commands.CreateInvitation;
using SharedCookbook.Application.Invitations.Commands.DeleteInvitation;
using SharedCookbook.Domain.Entities;
using SharedCookbook.Domain.Enums;

namespace SharedCookbook.Application.FunctionalTests.Invitations.Commands.Permissions;

using static Testing;
using static Common.CookbookPermissionScenario;

public class WhenNonMemberDeletesInvitation : BaseTestFixture
{
    private Guid _invitationId;

    [SetUp]
    public async Task SetUp()
    {
        _invitationId = await DeleteInvitationPermissionSetup.CreateInvitationAsOwner();
        await ActAsNonMember();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new DeleteInvitationCommand(_invitationId), StatusCodes.Status404NotFound);

    [Test]
    public async Task ShouldKeepTheInvitation() =>
        Assert.That(await FindAsync<CookbookInvitation>(_invitationId), Is.Not.Null);
}

public class WhenViewerDeletesInvitation : BaseTestFixture
{
    private Guid _invitationId;

    [SetUp]
    public async Task SetUp()
    {
        _invitationId = await DeleteInvitationPermissionSetup.CreateInvitationAsOwner(MembershipTier.Viewer);
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new DeleteInvitationCommand(_invitationId), StatusCodes.Status404NotFound);

    [Test]
    public async Task ShouldKeepTheInvitation() =>
        Assert.That(await FindAsync<CookbookInvitation>(_invitationId), Is.Not.Null);
}

public class WhenContributorDeletesInvitation : BaseTestFixture
{
    private Guid _invitationId;

    [SetUp]
    public async Task SetUp()
    {
        _invitationId = await DeleteInvitationPermissionSetup.CreateInvitationAsOwner();
        await ActAsContributor();
    }

    [Test]
    public async Task ShouldReturnNotFound() =>
        await AssertStatusAsync(new DeleteInvitationCommand(_invitationId), StatusCodes.Status404NotFound);

    [Test]
    public async Task ShouldKeepTheInvitation() =>
        Assert.That(await FindAsync<CookbookInvitation>(_invitationId), Is.Not.Null);
}

public class WhenRecipientDeletesInvitation : BaseTestFixture
{
    private Guid _invitationId;

    [SetUp]
    public async Task SetUp()
    {
        _invitationId = await DeleteInvitationPermissionSetup.CreateInvitationAsOwner();
        await RunAsExistingUserAsync(InviteeEmail);
    }

    [Test]
    public async Task ShouldDeleteTheInvitation()
    {
        await SendAsync(new DeleteInvitationCommand(_invitationId));

        Assert.That(await FindAsync<CookbookInvitation>(_invitationId), Is.Null);
    }
}

file static class DeleteInvitationPermissionSetup
{
    internal static async Task<Guid> CreateInvitationAsOwner(
        MembershipTier contributorTier = MembershipTier.Contributor)
    {
        await EnsureInviteeExists();
        var context = await CreateWithContributor(contributorTier);
        await ActAsOwner();
        return await OkValueAsync<Guid>(new CreateInvitationCommand(context.CookbookId, InviteeEmail));
    }
}
