using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Queries.GetMembership;

public sealed record GetMembershipQuery(Guid Id) : IRequest<IResult>;

public sealed class GetMembershipQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMembershipQuery, IResult>
{
    public async Task<IResult> Handle(GetMembershipQuery query, CancellationToken ct = default)
    {
        var membership = await context.CookbookMemberships
            .FirstOrDefaultAsync(item => item.Id == query.Id, ct);
        if (membership is null) return Results.NotFound();

        return Results.Ok(new MembershipDto
        {
            Id = membership.Id,
            Tier = membership.Tier,
            Name = membership.DisplayName,
        });
    }
}
