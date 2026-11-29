using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Common.Performance;
using SharedCookbook.Application.RecipeDrafting;

namespace SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromUrl;

[LongRunningRequest(LongRunningRequestCategory.ExternalApi)]
public sealed record ParseRecipeFromUrlCommand(string Url, bool ExtractFromVideo = false) : IRequest<IResult>;

public sealed class ParseRecipeCommandHandler(
    IRecipeUrlParser recipeUrlParser)
    : IRequestHandler<ParseRecipeFromUrlCommand, IResult>
{
    public async Task<IResult> Handle(ParseRecipeFromUrlCommand request, CancellationToken ct = default)
    {
        if (YouTubeImportUrls.IsLongForm(request.Url)) return Results.UnprocessableEntity();

        bool extractFromVideo = request.ExtractFromVideo && VideoRecipeUrls.UsesVideoExtraction(request.Url);
        var dto = await recipeUrlParser.Parse(request.Url, extractFromVideo, ct);
        return Results.Ok(dto);
    }
}
