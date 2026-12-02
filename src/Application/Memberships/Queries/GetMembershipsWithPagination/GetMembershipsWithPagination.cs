using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

public sealed record GetMembershipsWithPaginationQuery : IRequest<IResult>
{
    public required Guid CookbookId { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public sealed class GetMembershipsWithPaginationQueryHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<GetMembershipsWithPaginationQuery, IResult>
{
    public async Task<IResult> Handle(GetMembershipsWithPaginationQuery request, CancellationToken ct = default)
    {
        if (!await context.CookbookMemberships.IsMemberAsync(request.CookbookId, user.Id!, ct))
            return Results.NotFound();

        var page = await context.CookbookMemberships
            .AsNoTracking()
            .QueryDtos(request.CookbookId, request.PageNumber, request.PageSize, ct);
        return Results.Ok(page);
    }
}

