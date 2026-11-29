using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;

namespace SharedCookbook.Application.Recipes.Queries.GetRecipe;

public sealed record GetRecipeQuery(Guid Id) : IRequest<IResult>;

public sealed class GetRecipeQueryHandler(
    IApplicationDbContext context,
    IUser user,
    IOptions<ImageUploadOptions> options)
    : IRequestHandler<GetRecipeQuery, IResult>
{
    public async Task<IResult> Handle(GetRecipeQuery request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var dto = await context.Recipes.GetDetailedDtoById(request.Id, options.Value.ImageBaseUrl, ct);
        if (dto is null) return Results.NotFound();

        dto.IsAuthor = IsCallerAuthorOfRecipe(user.Id, dto);

        return Results.Ok(dto);
    }
    
    private static bool IsCallerAuthorOfRecipe(string userId, RecipeDetailedDto recipe) =>
        !string.IsNullOrWhiteSpace(recipe.AuthorId) && string.Equals(recipe.AuthorId, userId, StringComparison.Ordinal);
}
