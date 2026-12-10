using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;
namespace SharedCookbook.Application.Cookbooks.Commands.UpdateCookbook;

public sealed record UpdateCookbookCommand(Guid CookbookId, string? Title = null, string? Image = null)
    : IRequest<IResult>, ICookbookRequest;

public sealed class UpdateCookbookCommandHandler(
    IApplicationDbContext context,
    IOptions<ImageUploadOptions> options,
    ICookbookContext cookbookContext)
    : IRequestHandler<UpdateCookbookCommand, IResult>
{
    public async Task<IResult> Handle(UpdateCookbookCommand request, CancellationToken ct = default)
    {
        // checks
        if (!cookbookContext.Membership.CanEditCookbookDetails) return Results.Forbid();

        var cookbook = await context.Cookbooks.FirstOrDefaultAsync(cookbook => cookbook.Id == request.CookbookId, ct);
        if (cookbook is null) return Results.NotFound();

        // write
        cookbook.Title = request.Title ?? string.Empty;
        cookbook.Image = request.Image?.StripPrefixUrl(options.Value.ImageBaseUrl);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
