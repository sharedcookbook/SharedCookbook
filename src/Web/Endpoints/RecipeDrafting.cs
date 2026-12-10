using SharedCookbook.Application.RecipeDrafting.Commands.ApplyRecipeEditFromPrompt;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromImage;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromUrl;
using SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromVoice;
using SharedCookbook.Web.Infrastructure.RateLimiting;

namespace SharedCookbook.Web.Endpoints;

/// <summary>
/// Turns a URL, photo, voice transcript, or prompt into an unsaved recipe. Not scoped to a cookbook.
/// </summary>
public class RecipeDrafting : EndpointGroupBase
{
    public override string RoutePrefix => "/api/Recipes";

    public override void Map(RouteGroupBuilder builder)
    {
        builder.DisableAntiforgery();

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
        return;

        RouteHandlerBuilder MapParse(Delegate handler, string pattern) =>
            builder.MapPost(handler, pattern)
                .RequireAuthorization()
                .RequireRateLimiting(RateLimitPolicyNames.RecipeParsingDaily)
                .Produces<CreateRecipeDto>()
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status429TooManyRequests);
    }

    private static Task<CreateRecipeDto> ParseFromImage(
        ISender sender,
        [FromForm] IFormFile file,
        CancellationToken ct = default) =>
        sender.Send(new ParseRecipeFromImageCommand(file), ct);

    private static Task<CreateRecipeDto> ParseFromUrl(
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
