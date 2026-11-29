using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;

namespace SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;

public sealed record CreateCookbookCommand(string Title, string? Image = null) : IRequest<IResult>;

public sealed class CreateCookbookCommandHandler(
    IApplicationDbContext context,
    IUser user,
    IIdentityService identityService,
    IOptions<ImageUploadOptions> options) : IRequestHandler<CreateCookbookCommand, IResult>
{
    public async Task<IResult> Handle(CreateCookbookCommand request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        string? image = request.Image?.StripPrefixUrl(options.Value.ImageBaseUrl);
        var displayName = await identityService.GetDisplayNameAsync(user.Id, ct);

        var cookbook = Cookbook.Create(request.Title, user.Id, image, displayName);

        await context.Cookbooks.AddAsync(cookbook, ct);
        await context.SaveChangesAsync(ct);

        return Results.Ok(cookbook.Id);
    }
}
