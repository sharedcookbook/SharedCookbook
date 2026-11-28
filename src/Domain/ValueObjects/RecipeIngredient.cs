namespace SharedCookbook.Domain.ValueObjects;

public sealed class RecipeIngredient : ValueObject
{
    public required string Name
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, Constraints.NameMaxLength, nameof(Name));
            field = value;
        }
    }

    public required int Ordinal { get; init; }

    public required bool Optional { get; init; }

    public struct Constraints
    {
        public const int NameMaxLength = 255;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return (Name, Ordinal, Optional);
    }
}
