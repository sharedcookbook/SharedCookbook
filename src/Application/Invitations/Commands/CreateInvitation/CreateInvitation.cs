using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Invitations.Queries.ExistsFor;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Invitations.Commands.CreateInvitation;

public sealed record CreateInvitationCommand(Guid CookbookId, string Email) : IRequest<IResult>;

public sealed class CreateInvitationCommandHandler(
    IApplicationDbContext context,
    IIdentityService identityService,
    IUser user
) : IRequestHandler<CreateInvitationCommand, IResult>
{
    public async Task<IResult> Handle(CreateInvitationCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(command.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanSendInvite) return Results.Forbid();

        string? recipientId = await identityService.GetIdByEmailAsync(command.Email.Trim(), ct);
        if (recipientId is null) return Results.NotFound();

        if (await context.CookbookMemberships.ExistsFor(command.CookbookId, recipientId, ct)
            || await context.CookbookInvitations.HasActiveInvite(command.CookbookId, recipientId, ct))
            return Results.Conflict();

        // write
        var invitation = CookbookInvitation.Create(command.CookbookId, recipientId, actorMembership.DisplayName);

        context.CookbookInvitations.Add(invitation);
        await context.SaveChangesAsync(ct);

        return Results.Ok(invitation.Id);
    }
}
