using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Images.Commands.CreateImages;

namespace SharedCookbook.Application.Recipes.Queries.GetRecipe;

public sealed record GetRecipeQuery(Guid CookbookId, Guid Id) : IRequest<IResult>, ICookbookRequest;

public sealed class GetRecipeQueryHandler(
    IApplicationDbContext context,
    IUser user,
    IOptions<ImageUploadOptions> options)
    : IRequestHandler<GetRecipeQuery, IResult>
{
    public async Task<IResult> Handle(GetRecipeQuery request, CancellationToken ct = default)
    {
        var dto = await context.Recipes.GetDetailedDtoById(
            request.Id,
            request.CookbookId,
            options.Value.ImageBaseUrl,
            ct);
        if (dto is null) return Results.NotFound();

        dto.IsAuthor = IsCallerAuthorOfRecipe(user.Id, dto);

        return Results.Ok(dto);
    }
    
    private static bool IsCallerAuthorOfRecipe(string? userId, RecipeDetailedDto recipe) =>
        !string.IsNullOrWhiteSpace(recipe.AuthorId) && string.Equals(recipe.AuthorId, userId, StringComparison.Ordinal);
}
