using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Invitations.Queries.ExistsFor;
namespace SharedCookbook.Application.Invitations.Commands.CreateInvitation;

public sealed record CreateInvitationCommand(Guid CookbookId, string Email) : IRequest<IResult>, ICookbookRequest;

public sealed class CreateInvitationCommandHandler(
    IApplicationDbContext context,
    IIdentityService identityService,
    ICookbookContext cookbookContext
) : IRequestHandler<CreateInvitationCommand, IResult>
{
    public async Task<IResult> Handle(CreateInvitationCommand command, CancellationToken ct = default)
    {
        // checks
        if (!cookbookContext.Membership.CanSendInvite) return Results.Forbid();

        string? recipientId = await identityService.GetIdByEmailAsync(command.Email.Trim(), ct);
        if (recipientId is null) return Results.NotFound();

        if (await context.CookbookMemberships.ExistsFor(command.CookbookId, recipientId, ct)
            || await context.CookbookInvitations.HasActiveInvite(command.CookbookId, recipientId, ct))
            return Results.Conflict();

        // write
        var invitation = CookbookInvitation.Create(command.CookbookId, recipientId, cookbookContext.Membership.DisplayName);

        context.CookbookInvitations.Add(invitation);
        await context.SaveChangesAsync(ct);

        return Results.Ok(invitation.Id);
    }
}
