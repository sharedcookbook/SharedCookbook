using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Recipes.Commands.DeleteRecipe;

public record DeleteRecipeCommand(Guid CookbookId, Guid Id) : IRequest<IResult>, ICookbookRequest;

public class DeleteRecipeCommandHandler(IApplicationDbContext context, ICookbookContext cookbookContext)
    : IRequestHandler<DeleteRecipeCommand, IResult>
{
    public async Task<IResult> Handle(DeleteRecipeCommand command, CancellationToken ct = default)
    {
        // checks
        var recipeToDelete = await context.Recipes.FirstOrDefaultAsync(
            recipe => recipe.Id == command.Id && recipe.CookbookId == command.CookbookId, ct);
        if (recipeToDelete is null) return Results.NotFound();

        if (!cookbookContext.Membership.CanDeleteRecipe(recipeToDelete)) return Results.Forbid();

        // write
        context.Recipes.Remove(recipeToDelete);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
