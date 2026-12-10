using SharedCookbook.Application.Common.Performance;
using SharedCookbook.Application.RecipeDrafting;

namespace SharedCookbook.Application.RecipeDrafting.Commands.ParseRecipeFromUrl;

[LongRunningRequest(LongRunningRequestCategory.ExternalApi)]
public sealed record ParseRecipeFromUrlCommand(string Url, bool ExtractFromVideo = false) : IRequest<CreateRecipeDto>;

public sealed class ParseRecipeCommandHandler(
    IRecipeUrlParser recipeUrlParser)
    : IRequestHandler<ParseRecipeFromUrlCommand, CreateRecipeDto>
{
    private const string LongFormYouTubeMessage = "Only YouTube Shorts are supported.";

    public async Task<CreateRecipeDto> Handle(ParseRecipeFromUrlCommand request, CancellationToken ct = default)
    {
        if (YouTubeImportUrls.IsLongForm(request.Url))
            throw new UnprocessableContentException(LongFormYouTubeMessage);

        bool extractFromVideo = request.ExtractFromVideo && VideoRecipeUrls.UsesVideoExtraction(request.Url);
        return await recipeUrlParser.Parse(request.Url, extractFromVideo, ct);
    }
}
