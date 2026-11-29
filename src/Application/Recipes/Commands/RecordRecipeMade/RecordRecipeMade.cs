using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Recipes.Commands.RecordRecipeMade;

public sealed record RecordRecipeMadeCommand(Guid RecipeId) : IRequest<IResult>;

public sealed class RecordRecipeMadeCommandHandler(
    IApplicationDbContext context,
    IUser user)
    : IRequestHandler<RecordRecipeMadeCommand, IResult>
{
    public async Task<IResult> Handle(RecordRecipeMadeCommand request, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var recipe = await context.Recipes.FirstOrDefaultAsync(recipe => recipe.Id == request.RecipeId, ct);
        if (recipe is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(recipe.CookbookId, user.Id, ct);
        if (actorMembership is null) return Results.Forbid();

        // write
        recipe.RecordMade(user.Id);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
