using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Queries.GetMembershipByCookbook;

public sealed record GetMembershipByCookbookQuery(Guid CookbookId) : IRequest<IResult>, ICookbookRequest;

public sealed class GetMembershipByCookbookAndEmailQueryHandler(ICookbookContext cookbookContext)
    : IRequestHandler<GetMembershipByCookbookQuery, IResult>
{
    public Task<IResult> Handle(
        GetMembershipByCookbookQuery query,
        CancellationToken ct = default)
    {
        var membership = cookbookContext.Membership;

        return Task.FromResult(Results.Ok(new MembershipDto
        {
            Id = membership.Id,
            Tier = membership.Tier,
            Name = membership.DisplayName,
        }));
    }
}
