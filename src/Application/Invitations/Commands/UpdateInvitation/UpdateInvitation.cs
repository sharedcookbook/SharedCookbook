using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Invitations.Commands.UpdateInvitation;

public sealed record UpdateInvitationCommand(Guid Id, InvitationStatus NewStatus) : IRequest<IResult>;

public sealed class UpdateInvitationCommandHandler(
    IApplicationDbContext context,
    IInvitationResponder responder,
    IUser user)
    : IRequestHandler<UpdateInvitationCommand, IResult>
{
    public async Task<IResult> Handle(UpdateInvitationCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var invitation = await context.CookbookInvitations
            .FirstOrDefaultAsync(item => item.Id == command.Id, ct);
        if (invitation is null) return Results.NotFound();

        if (invitation.IsNotFor(user.Id)) return Results.Forbid();

        // write
        await responder.Respond(invitation, command.NewStatus, ct);
        return Results.NoContent();
    }
}
