namespace SharedCookbook.Domain.ValueObjects;

public sealed class RecipeNutrition : ValueObject
{
    public int? Calories { get; init; }

    public int? Protein { get; init; }

    public int? Fat { get; init; }

    public int? Carbohydrates { get; init; }

    public int? Sugar { get; init; }

    public int? Fiber { get; init; }

    public int? Sodium { get; init; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return (Calories, Protein, Fat, Carbohydrates, Sugar, Fiber, Sodium);
    }
}
