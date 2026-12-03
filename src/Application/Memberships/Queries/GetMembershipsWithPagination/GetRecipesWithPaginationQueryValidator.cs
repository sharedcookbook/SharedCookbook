namespace SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

public class GetMembershipsWithPaginationQueryValidator : AbstractValidator<GetMembershipsWithPaginationQuery>
{
    public GetMembershipsWithPaginationQueryValidator()
    {
        RuleFor(x => x.CookbookId)
            .NotEmpty();

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 500)
            .WithMessage("PageSize must be between 1 and 500.");
    }
}
