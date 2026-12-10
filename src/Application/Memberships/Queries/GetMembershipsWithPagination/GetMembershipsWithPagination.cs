using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

public sealed record GetMembershipsWithPaginationQuery : IRequest<IResult>, ICookbookRequest
{
    public required Guid CookbookId { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public sealed class GetMembershipsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMembershipsWithPaginationQuery, IResult>
{
    public async Task<IResult> Handle(GetMembershipsWithPaginationQuery request, CancellationToken ct = default)
    {
        var page = await context.CookbookMemberships
            .AsNoTracking()
            .QueryDtos(request.CookbookId, request.PageNumber, request.PageSize, ct);
        return Results.Ok(page);
    }
}

