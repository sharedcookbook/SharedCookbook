using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Queries.GetMembership;

public sealed record GetMembershipQuery(Guid CookbookId, Guid Id) : IRequest<IResult>, ICookbookRequest;

public sealed class GetMembershipQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMembershipQuery, IResult>
{
    public async Task<IResult> Handle(GetMembershipQuery query, CancellationToken ct = default)
    {
        var membership = await context.CookbookMemberships
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == query.Id && item.CookbookId == query.CookbookId, ct);
        if (membership is null) return Results.NotFound();

        return Results.Ok(new MembershipDto
        {
            Id = membership.Id,
            Tier = membership.Tier,
            Name = membership.DisplayName,
        });
    }
}
