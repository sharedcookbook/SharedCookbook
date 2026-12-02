using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Common.Security;
using SharedCookbook.Application.Images.Commands.CreateImages;

namespace SharedCookbook.Application.InvitationTokens.Queries.GetInvitationToken;

public record GetInvitationTokenQuery([property: RedactLog] string Token) : IRequest<IResult>;

public class GetInvitationPreviewQueryHandler(
    IApplicationDbContext context,
    IIdentityService service,
    IOptions<ImageUploadOptions> options)
    : IRequestHandler<GetInvitationTokenQuery, IResult>
{
    public async Task<IResult> Handle(GetInvitationTokenQuery query, CancellationToken ct = default)
    {
        var link = TokenLink.Parse(query.Token);

        var token = await context.InvitationTokens.GetByPublicId(link.TokenId, ct);
        if (token is null) return Results.NotFound();

        ArgumentNullException.ThrowIfNull(token.Cookbook);

        string? senderId = token.CreatedBy;
        ArgumentException.ThrowIfNullOrWhiteSpace(senderId);

        // TODD what's going on here now? simplify or use a different method
        var sender = await service.FindByIdAsync(senderId, ct);
        if (sender is not { } found) return Results.NotFound();
        string? name = found.DisplayName;

        return Results.Ok(new InvitationDto
        {
            Id = token.Id,
            CookbookId = token.Cookbook.Id,
            SenderName = name,
            CookbookImage = token.Cookbook.Image?.EnsurePrefixUrl(options.Value.ImageBaseUrl),
            CookbookTitle = token.Cookbook.Title,
        });
    }
}
