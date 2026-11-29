using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Queries.GetMembershipByCookbook;

public sealed record GetMembershipByCookbookQuery(Guid CookbookId) : IRequest<IResult>;

public sealed class GetMembershipByCookbookAndEmailQueryHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<GetMembershipByCookbookQuery, IResult>
{
    public async Task<IResult> Handle(
        GetMembershipByCookbookQuery query,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var membership = await context.CookbookMemberships.GetByCookbookAndUser(query.CookbookId, user.Id, ct);
        if (membership is null) return Results.NotFound();

        return Results.Ok(new MembershipDto
        {
            Id = membership.Id,
            Tier = membership.Tier,
            Name = membership.DisplayName,
        });
    }
}
