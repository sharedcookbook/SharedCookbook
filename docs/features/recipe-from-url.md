# Recipe from URL

The mobile app lets a user paste a link to a recipe on the web (a blog, AllRecipes, etc.). The API fetches structured recipe data from an external service and returns a draft the client can edit before saving.

Implemented with the **Spoonacular** recipe-extract API via [IRecipeUrlParser](../../src/Application/Common/Interfaces/IRecipeUrlParser.cs) (`SpoonacularApiParser`).

## Flow

1. Client sends the recipe page URL (and optionally asks for video extraction).
2. [ParseRecipeFromUrl](../../src/Application/RecipeDrafting/Commands/ParseRecipeFromUrl/ParseRecipeFromUrl.cs) delegates to the parser.
3. [SpoonacularApiParser](../../src/Infrastructure/RecipeUrlParser/SpoonacularApiParser.cs) calls Spoonacular’s extract endpoint, deserializes the response, and maps it to `CreateRecipeDto`.
4. If Spoonacular returns an image URL, the parser tries to **re-host** it in our S3 bucket through [IImageUploader](../../src/Application/Common/Interfaces/IImageUploader.cs) (`S3ImageUploader`). Upload failure is logged and ignored so a bad image does not block the import.
5. Client reviews the draft and saves via normal recipe create.

Endpoint: `POST /api/recipes/parse-from-url` in [RecipeDrafting.cs](../../src/Web/Endpoints/RecipeDrafting.cs).

## Parse decisions

[ParseRecipeFromUrl](../../src/Application/RecipeDrafting/Commands/ParseRecipeFromUrl/ParseRecipeFromUrl.cs) rejects a long-form YouTube link with `UnprocessableContentException` (422 problem details) before Spoonacular is called. `extractFromVideo` is sent as true only when the client set the flag and [VideoRecipeUrls](../../src/Application/RecipeDrafting/VideoRecipeUrls.cs) matches the host: TikTok, Instagram, Pinterest, `pin.it`, or a YouTube Shorts path (`/shorts`). Every other URL, including a blog whose client asked for video, uses the ordinary page extract. The response is an unsaved `CreateRecipeDto`.

```mermaid
flowchart TD
    start(["POST /api/recipes/parse-from-url"]) --> longForm{Long-form YouTube?}
    longForm -->|yes| reject(["422 Only YouTube Shorts are allowed"])
    longForm -->|no| videoFlag{Client asked for video and the host qualifies?}
    videoFlag -->|yes| extractVideo["Spoonacular extract, extractFromVideo true"]
    videoFlag -->|no| extractPage["Spoonacular extract, extractFromVideo false"]
    extractVideo --> http
    extractPage --> http
    http{Spoonacular returned success?}
    http -->|no| fail([Fail the import])
    http -->|yes| directions{Analyzed instructions present?}
    directions -->|yes| analyzed[One direction per analyzed step]
    directions -->|no| raw[Split instructions on blank lines]
    raw --> numbered{One block with several numbered steps?}
    numbered -->|yes| splitSteps[Split on the step numbers]
    numbered -->|no| image
    analyzed --> image
    splitSteps --> image
    image{Valid image URL?}
    image -->|no| draft([Return draft with no image])
    image -->|yes| upload[Re-host the image in S3]
    upload --> uploaded{Upload result?}
    uploaded -->|succeeded| draftWithImage([Return draft with the S3 image])
    uploaded -->|request cancelled| abort([Abort the request])
    uploaded -->|other failure| draft
```

Long-form YouTube is `youtube.com`, `youtube-nocookie.com`, or `youtu.be` when the path is outside `/shorts`. Directions come from `AnalyzedInstructionDirectionsParser` when Spoonacular returned analyzed steps, and from `RawInstructionDirectionsParser` otherwise. A failed S3 upload is logged and the draft still returns, with no image. Cancellation of the request is rethrown.

## Where to look in code

| Area | Path |
|------|------|
| HTTP endpoint | [src/Web/Endpoints/RecipeDrafting.cs](../../src/Web/Endpoints/RecipeDrafting.cs) |
| Command | [src/Application/RecipeDrafting/Commands/ParseRecipeFromUrl/](../../src/Application/RecipeDrafting/Commands/ParseRecipeFromUrl/) |
| Spoonacular client + mapping | [src/Infrastructure/RecipeUrlParser/](../../src/Infrastructure/RecipeUrlParser/) |
| Config (`ApiKey`, `BaseUrl`) | `RecipeUrlParserOptions` - [DependencyInjection.cs](../../src/Infrastructure/DependencyInjection.cs), secrets in [fly.md](../deploy/fly.md#secrets) |
| Image re-host | [S3ImageUploader](../../src/Infrastructure/FileStorage/S3ImageUploader.cs) |

Direction text from Spoonacular uses `AnalyzedInstructionDirectionsParser` when structured steps are present, otherwise `RawInstructionDirectionsParser` (paragraph breaks, numbered-step fallback).

## Operational notes

- **Spoonacular API key** is required in every environment; without it, imports fail at the HTTP call.
- **`extractFromVideo`** is forwarded only for TikTok, Instagram, Pinterest, `pin.it`, and a YouTube Shorts link. Spoonacular charges the video rate whenever the flag is true, so a blog or any other page stays on the ordinary extract even if the client asks for video.
- **Costs and quotas** are on Spoonacular’s side; this is the only paid third-party call in the recipe-import family besides OpenAI (voice).
- Spoonacular failures surface as a generic HTTP error to the client; check logs for status code and reason phrase.
