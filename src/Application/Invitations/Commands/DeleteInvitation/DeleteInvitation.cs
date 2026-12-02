using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Invitations.Commands.DeleteInvitation;

public sealed record DeleteInvitationCommand(Guid Id) : IRequest<IResult>;

public sealed class DeleteInvitationCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<DeleteInvitationCommand, IResult>
{
    public async Task<IResult> Handle(DeleteInvitationCommand command, CancellationToken ct = default)
    {
        var invitation = await context.CookbookInvitations
            .FirstOrDefaultAsync(invitation => invitation.Id == command.Id, ct);
        if (invitation is null || invitation.IsNotFor(user.Id)) return Results.NotFound();

        context.CookbookInvitations.Remove(invitation);
        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
