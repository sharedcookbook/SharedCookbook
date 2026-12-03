namespace SharedCookbook.Application.Invitations.Queries.GetInvitationsWithPagination;

public class GetInvitationsWithPaginationQueryValidator : AbstractValidator<GetInvitationsWithPaginationQuery>
{
    public GetInvitationsWithPaginationQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 500)
            .WithMessage("PageSize must be between 1 and 500.");
    }
}
