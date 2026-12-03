namespace SharedCookbook.Application.Cookbooks.Queries.GetCookbooksWithPagination;

public sealed class GetCookbooksWithPaginationQueryValidator : AbstractValidator<GetCookbooksWithPaginationQuery>
{
    public GetCookbooksWithPaginationQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 500)
            .WithMessage("PageSize must be between 1 and 500.");
    }
}
