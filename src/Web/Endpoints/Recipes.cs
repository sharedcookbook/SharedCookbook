using SharedCookbook.Application.RecipeDrafting.Commands.ApplyRecipeEditFromPrompt;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromImage;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromUrl;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromVoice;
using SharedCookbook.Application.Recipes.Commands.CreateRecipe;
using SharedCookbook.Application.Recipes.Commands.DeleteRecipe;
using SharedCookbook.Application.Recipes.Commands.RecordRecipeMade;
using SharedCookbook.Application.Recipes.Commands.UpdateRecipe;
using SharedCookbook.Application.Recipes.Queries.GetRecipe;
using SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;
using SharedCookbook.Web.Infrastructure.RateLimiting;

namespace SharedCookbook.Web.Endpoints;

public class Recipes : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder builder)
    {
        builder.DisableAntiforgery();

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
            .ProducesProblem(StatusCodes.Status403Forbidden);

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
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        MapParse(ParseFromUrl, "/parse-from-url")
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
        MapParse(ParseFromImage, "/parse-from-image");
        MapParse(ParseFromVoice, "/parse-from-voice");

        builder.MapPost(ApplyEditFromPrompt, pattern: "/apply-prompt")
            .RequireAuthorization()
            .RequireRateLimiting(RateLimitPolicyNames.RecipeParsingDaily)
            .Produces<RecipeDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        RouteHandlerBuilder MapParse(Delegate handler, string pattern) =>
            builder.MapPost(handler, pattern)
                .RequireAuthorization()
                .RequireRateLimiting(RateLimitPolicyNames.RecipeParsingDaily)
                .Produces<CreateRecipeDto>()
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status429TooManyRequests);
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
        [FromBody] CreateRecipeCommand command,
        CancellationToken ct = default) =>
        sender.Send(command, ct);

    private static async Task<IResult> Update(
        ISender sender,
        [FromRoute] Guid id,
        [FromBody] UpdateRecipeCommand command,
        CancellationToken ct = default)
    {
        if (id != command.Recipe.Id) return Results.BadRequest();
        return await sender.Send(command, ct);
    }

    private static Task<IResult> Delete(ISender sender, [FromRoute] Guid id, CancellationToken ct = default)
        => sender.Send(new DeleteRecipeCommand(id), ct);

    private static Task<IResult> RecordMade(ISender sender, [FromRoute] Guid id, CancellationToken ct = default)
        => sender.Send(new RecordRecipeMadeCommand(id), ct);

    private static Task<CreateRecipeDto> ParseFromImage(
        ISender sender,
        [FromForm] IFormFile file,
        CancellationToken ct = default) =>
        sender.Send(new ParseRecipeFromImageCommand(file), ct);

    private static Task<IResult> ParseFromUrl(
        ISender sender,
        [FromBody] ParseRecipeFromUrlCommand command,
        CancellationToken ct = default) =>
        sender.Send(command, ct);

    private static Task<CreateRecipeDto> ParseFromVoice(
        ISender sender,
        [FromBody] ParseRecipeFromVoiceCommand command,
        CancellationToken ct = default) =>
        sender.Send(command, ct);

    private static Task<RecipeDto> ApplyEditFromPrompt(
        ISender sender,
        [FromBody] ApplyRecipeEditFromPromptCommand command,
        CancellationToken ct = default) =>
        sender.Send(command, ct);
}
