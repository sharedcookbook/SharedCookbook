using SharedCookbook.Domain.ValueObjects;

namespace SharedCookbook.Domain.Entities;

public sealed class Recipe : BaseAuditableEntity
{
    public Guid CookbookId { get; init; }

    public required string Title { get; set; }

    public string? AuthorDisplayName { get; init; }

    public string? Summary { get; set; }

    public string? Thumbnail { get; set; }

    public string? VideoPath { get; set; }

    public int? Servings { get; set; }

    public int MadeCount { get; private set; }

    public void RecordMade(string actorUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

        MadeCount++;
        AddDomainEvent(new RecipeMadeEvent(Id, CookbookId, actorUserId));
    }

    public required Timing Timing { get; set; }

    public required DietaryTags DietaryTags { get; set; }

    public required MealTypes MealTypes { get; set; }

    public Cookbook? Cookbook { get; init; }

    public RecipeNutrition? Nutrition { get; init; }

    public List<RecipeDirection> Directions { get; init; } = [];

    public List<IngredientSection> IngredientSections { get; init; } = [];

    public List<RecipeImage> Images { get; init; } = [];

    public struct Constraints
    {
        public const int MaxImageLength = 6;
        public const int MaxDirectionCount = 40;
        public const int MaxIngredientCount = 40;
        public const int MaxIngredientSectionCount = 6;
        public const int TitleMaxLength = 255;
        public const int SummaryMaxLength = 2048;
        public const int ThumbnailMaxLength = 2048;
        public const int VideoPathMaxLength = 2048;
        public const int MaxTimeInMinutes = 10080; // one week
    }
}
