namespace SharedCookbook.Application.Recipes.Queries.GetRecipe;

public class GetRecipeQueryValidator : AbstractValidator<GetRecipeQuery>
{
    public GetRecipeQueryValidator()
    {
        RuleFor(recipe => recipe.CookbookId).NotEmpty();
        RuleFor(recipe => recipe.Id)
            .NotEmpty();
    }
}
