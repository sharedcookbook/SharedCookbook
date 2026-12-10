using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Recipes.Commands.RecordRecipeMade;

public sealed record RecordRecipeMadeCommand(Guid CookbookId, Guid RecipeId) : IRequest<IResult>, ICookbookRequest;

public sealed class RecordRecipeMadeCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<RecordRecipeMadeCommand, IResult>
{
    public async Task<IResult> Handle(RecordRecipeMadeCommand request, CancellationToken ct = default)
    {
        // checks
        var recipe = await context.Recipes.FirstOrDefaultAsync(
            recipe => recipe.Id == request.RecipeId && recipe.CookbookId == request.CookbookId, ct);
        if (recipe is null) return Results.NotFound();

        // write
        recipe.RecordMade(user.Id!);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
