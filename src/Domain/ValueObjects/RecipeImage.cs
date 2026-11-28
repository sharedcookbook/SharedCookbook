namespace SharedCookbook.Domain.ValueObjects;

public sealed class RecipeImage : ValueObject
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

    public struct Constraints
    {
        public const int NameMaxLength = 2048;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return (Name, Ordinal);
    }
}
