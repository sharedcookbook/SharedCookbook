using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.InvitationTokens.Commands.CreateInvitationToken;

public sealed record CreateInvitationTokenCommand(Guid CookbookId) : IRequest<IResult>;

public sealed class CreateInvitationTokenCommandHandler(
    IApplicationDbContext context,
    IInvitationTokenFactory factory,
    IUser user)
    : IRequestHandler<CreateInvitationTokenCommand, IResult>
{
    public async Task<IResult> Handle(CreateInvitationTokenCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(command.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanSendInvite) return Results.Forbid();

        // write
        var mintedToken = factory.Mint();
        var issuedToken = InvitationToken.IssueNewToken(mintedToken.HashDetails, command.CookbookId);

        await context.InvitationTokens.AddAsync(issuedToken, ct);
        await context.SaveChangesAsync(ct);

        string token = new TokenLink(issuedToken.PublicId, mintedToken.InviteToken).ToString();

        return Results.Ok(new InvitationTokenDto(token));
    }
}
