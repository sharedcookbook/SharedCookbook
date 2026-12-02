using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;

public record GetRecipesQuery(Guid CookbookId, string? Search = null, int PageNumber = 1, int PageSize = 10)
    : IRequest<IResult>;

public class GetRecipesWithPaginationQueryHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<GetRecipesQuery, IResult>
{
    public async Task<IResult> Handle(GetRecipesQuery query, CancellationToken ct = default)
    {
        if (!await context.CookbookMemberships.IsMemberAsync(query.CookbookId, user.Id!, ct)) return Results.NotFound();

        var page = await context.Recipes.QueryBriefDtos(query.CookbookId, query.PageNumber, query.PageSize, ct);
        return Results.Ok(page);
    }
}
