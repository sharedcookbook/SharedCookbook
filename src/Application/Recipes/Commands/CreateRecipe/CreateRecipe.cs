using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SharedCookbook.Application.Common.Mappings;
using SharedCookbook.Application.Images.Commands.CreateImages;
using SharedCookbook.Application.Memberships.Queries.FindForUser;
using SharedCookbook.Domain.ValueObjects;

namespace SharedCookbook.Application.Recipes.Commands.CreateRecipe;

public sealed record CreateRecipeCommand : IRequest<IResult>
{
    public required CreateRecipeDto Recipe { get; init; }
}

public sealed class CreateRecipeCommandHandler(
    IApplicationDbContext context,
    IOptions<ImageUploadOptions> options,
    IUser user)
    : IRequestHandler<CreateRecipeCommand, IResult>
{
    public async Task<IResult> Handle(CreateRecipeCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(command.Recipe.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanAddRecipe) return Results.Forbid();

        // write
        var entity = new Recipe
        {
            Title = command.Recipe.Title,
            CookbookId = command.Recipe.CookbookId,
            AuthorDisplayName = actorMembership.DisplayName,
            Summary = command.Recipe.Summary,
            Timing = new Timing(
                command.Recipe.PreparationTimeInMinutes,
                command.Recipe.CookingTimeInMinutes,
                command.Recipe.BakingTimeInMinutes),
            Servings = command.Recipe.Servings,
            DietaryTags = new DietaryTags(
                command.Recipe.IsVegetarian,
                command.Recipe.IsVegan,
                command.Recipe.IsGlutenFree,
                command.Recipe.IsDairyFree,
                command.Recipe.IsHealthy,
                command.Recipe.IsCheap,
                command.Recipe.IsLowFodmap,
                command.Recipe.IsHighProtein),
            MealTypes = new MealTypes(
                command.Recipe.IsBreakfast,
                command.Recipe.IsLunch,
                command.Recipe.IsDinner,
                command.Recipe.IsDessert,
                command.Recipe.IsSnack),
            Directions = command.Recipe.Directions.ToEntities(options.Value.ImageBaseUrl).ToList(),
            Images = command.Recipe.Images.ToEntities(options.Value.ImageBaseUrl).ToList(),
            IngredientSections = command.Recipe.IngredientSections.ToEntities().ToList()
        };

        context.Recipes.Add(entity);
        entity.AddDomainEvent(new RecipeCreatedEvent(entity));

        await context.SaveChangesAsync(ct);

        return Results.Ok(entity.Id);
    }
}
