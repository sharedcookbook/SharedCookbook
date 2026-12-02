using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Common.Security;
using SharedCookbook.Application.InvitationTokens.Queries.GetInvitationToken;

namespace SharedCookbook.Application.InvitationTokens.Commands.UpdateInvitationToken;

public sealed record UpdateInvitationTokenCommand(
    [property: RedactLog] string Token,
    InvitationStatus NewStatus) : IRequest<IResult>;

public sealed class UpdateInvitationTokenCommandHandler(
    IApplicationDbContext context,
    IInvitationTokenFactory factory,
    IInvitationResponder responder)
    : IRequestHandler<UpdateInvitationTokenCommand, IResult>
{
    public async Task<IResult> Handle(UpdateInvitationTokenCommand command, CancellationToken ct = default)
    {
        // checks
        var link = TokenLink.Parse(command.Token);
        var token = await context.InvitationTokens.GetByPublicId(link.TokenId, ct);
        if (token is null) return Results.NotFound();

        if (!factory.Verify(link.Secret, token.Digest) || !token.IsRedeemable) return Results.Conflict();

        // write
        await responder.Respond(token, command.NewStatus, ct);
        return Results.NoContent();
    }
}
