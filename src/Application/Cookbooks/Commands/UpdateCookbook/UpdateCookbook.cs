using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Cookbooks.Commands.UpdateCookbook;

public sealed record UpdateCookbookCommand(Guid Id, string? Title = null, string? Image = null) : IRequest<IResult>;

public sealed class UpdateCookbookCommandHandler(
    IApplicationDbContext context,
    IOptions<ImageUploadOptions> options,
    IUser user)
    : IRequestHandler<UpdateCookbookCommand, IResult>
{
    public async Task<IResult> Handle(UpdateCookbookCommand request, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var cookbook = await context.Cookbooks.FirstOrDefaultAsync(cookbook => cookbook.Id == request.Id, ct);
        if (cookbook is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(cookbook.Id, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanEditCookbookDetails) return Results.Forbid();

        // write
        cookbook.Title = request.Title ?? string.Empty;
        cookbook.Image = request.Image?.StripPrefixUrl(options.Value.ImageBaseUrl);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
