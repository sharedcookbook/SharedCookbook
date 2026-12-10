namespace SharedCookbook.Application.Recipes.Commands.RecordRecipeMade;

public class RecordRecipeMadeCommandValidator : AbstractValidator<RecordRecipeMadeCommand>
{
    public RecordRecipeMadeCommandValidator()
    {
        RuleFor(command => command.CookbookId).NotEmpty();
        RuleFor(command => command.RecipeId).NotEmpty();
    }
}
