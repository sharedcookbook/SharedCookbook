using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Memberships.Queries.GetMembership;

public sealed record GetMembershipQuery(Guid Id) : IRequest<IResult>;

public sealed class GetMembershipQueryHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<GetMembershipQuery, IResult>
{
    public async Task<IResult> Handle(GetMembershipQuery query, CancellationToken ct = default)
    {
        var membership = await context.CookbookMemberships
            .FirstOrDefaultAsync(item => item.Id == query.Id, ct);
        if (membership is null
            || !await context.CookbookMemberships.IsMemberAsync(membership.CookbookId, user.Id!, ct))
            return Results.NotFound();

        return Results.Ok(new MembershipDto
        {
            Id = membership.Id,
            Tier = membership.Tier,
            Name = membership.DisplayName,
        });
    }
}
