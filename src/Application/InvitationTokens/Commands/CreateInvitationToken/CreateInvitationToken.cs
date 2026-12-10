using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.InvitationTokens.Commands.CreateInvitationToken;

public sealed record CreateInvitationTokenCommand(Guid CookbookId) : IRequest<IResult>, ICookbookRequest;

public sealed class CreateInvitationTokenCommandHandler(
    IApplicationDbContext context,
    IInvitationTokenFactory factory,
    ICookbookContext cookbookContext)
    : IRequestHandler<CreateInvitationTokenCommand, IResult>
{
    public async Task<IResult> Handle(CreateInvitationTokenCommand command, CancellationToken ct = default)
    {
        // checks
        if (!cookbookContext.Membership.CanSendInvite) return Results.Forbid();

        // write
        var mintedToken = factory.Mint();
        var issuedToken = InvitationToken.IssueNewToken(mintedToken.HashDetails, command.CookbookId);

        await context.InvitationTokens.AddAsync(issuedToken, ct);
        await context.SaveChangesAsync(ct);

        string token = new TokenLink(issuedToken.PublicId, mintedToken.InviteToken).ToString();

        return Results.Ok(new InvitationTokenDto(token));
    }
}
