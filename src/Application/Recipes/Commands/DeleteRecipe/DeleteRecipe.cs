using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Recipes.Commands.DeleteRecipe;

public record DeleteRecipeCommand(Guid Id) : IRequest<IResult>;

public class DeleteRecipeCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<DeleteRecipeCommand, IResult>
{
    public async Task<IResult> Handle(DeleteRecipeCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var recipeToDelete = await context.Recipes.FirstOrDefaultAsync(recipe => recipe.Id == command.Id, ct);
        if (recipeToDelete is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(recipeToDelete.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanDeleteRecipe(recipeToDelete)) return Results.Forbid();

        // write
        context.Recipes.Remove(recipeToDelete);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
