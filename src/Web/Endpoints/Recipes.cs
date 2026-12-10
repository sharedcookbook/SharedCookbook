using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Application.Recipes.Commands.DeleteRecipe;
using SharedCookbook.Application.Recipes.Commands.RecordRecipeMade;
using SharedCookbook.Application.Recipes.Commands.UpdateRecipe;
using SharedCookbook.Application.Recipes.Queries.GetRecipe;
using SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;

namespace SharedCookbook.Web.Endpoints;

public class Recipes : EndpointGroupBase
{
    public override string RoutePrefix => "/api/Cookbooks/{cookbookId}/Recipes";

    public override void Map(RouteGroupBuilder builder)
    {
        builder.MapGet(GetById, pattern: "{id}")
            .RequireAuthorization()
            .Produces<RecipeDetailedDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapGet(List)
            .RequireAuthorization()
            .Produces<PaginatedList<RecipeBriefDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapPost(Create)
            .RequireAuthorization()
            .Produces<Guid>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapPut(Update, pattern: "{id}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapDelete(Delete, pattern: "{id}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        builder.MapPost(RecordMade, pattern: "{id}/made")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> GetById(
        ISender sender,
        [AsParameters] GetRecipeQuery query,
        CancellationToken ct = default) =>
        sender.Send(query, ct);

    private static Task<IResult> List(
        ISender sender,
        [AsParameters] GetRecipesQuery query,
        CancellationToken ct = default) => sender.Send(query, ct);

    private static Task<IResult> Create(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromBody] CreateRecipeDto recipe,
        CancellationToken ct = default) =>
        sender.Send(new CreateRecipeCommand { CookbookId = cookbookId, Recipe = recipe }, ct);

    private static async Task<IResult> Update(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromRoute] Guid id,
        [FromBody] UpdateRecipeDto recipe,
        CancellationToken ct = default)
    {
        if (id != recipe.Id) return Results.BadRequest();
        return await sender.Send(new UpdateRecipeCommand(cookbookId, recipe), ct);
    }

    private static Task<IResult> Delete(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromRoute] Guid id,
        CancellationToken ct = default)
        => sender.Send(new DeleteRecipeCommand(cookbookId, id), ct);

    private static Task<IResult> RecordMade(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromRoute] Guid id,
        CancellationToken ct = default)
        => sender.Send(new RecordRecipeMadeCommand(cookbookId, id), ct);
}
