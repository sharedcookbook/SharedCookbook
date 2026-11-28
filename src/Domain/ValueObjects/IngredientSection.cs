namespace SharedCookbook.Domain.ValueObjects;

public sealed class IngredientSection : ValueObject
{
    public required string Title
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, Constraints.TitleMaxLength, nameof(Title));
            field = value;
        }
    }

    public required int Ordinal { get; init; }

    public ICollection<RecipeIngredient> Ingredients { get; init; } = [];

    public struct Constraints
    {
        public const int TitleMaxLength = 255;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return (Title, Ordinal);
        foreach (var ingredient in Ingredients)
            yield return ingredient;
    }
}
