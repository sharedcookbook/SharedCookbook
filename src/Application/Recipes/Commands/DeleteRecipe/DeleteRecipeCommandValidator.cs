namespace SharedCookbook.Application.Recipes.Commands.DeleteRecipe;

public class DeleteRecipeCommandValidator : AbstractValidator<DeleteRecipeCommand>
{
    public DeleteRecipeCommandValidator()
    {
        RuleFor(command => command.CookbookId).NotEmpty();
        RuleFor(command => command.Id)
            .NotEmpty();
    }
}
