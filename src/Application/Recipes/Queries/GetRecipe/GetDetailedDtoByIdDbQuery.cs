using SharedCookbook.Application.Common.Mappings;

namespace SharedCookbook.Application.Recipes.Queries.GetRecipe;

internal static class GetDetailedDtoByIdDbQuery
{
    extension(IQueryable<Recipe> query)
    {
        internal async Task<RecipeDetailedDto?> GetDetailedDtoById(
            Guid id,
            string? userId,
            string imageBaseUrl,
            CancellationToken ct = default)
            => await query.AsNoTracking()
                .Where(recipe => recipe.Id == id)
                .Where(recipe => recipe.Cookbook!.Memberships.Any(membership => membership.CreatedBy == userId))
                .Select(RecipeMapping.ToDetailedDto(imageBaseUrl))
                .SingleOrDefaultAsync(ct);
    }
}
