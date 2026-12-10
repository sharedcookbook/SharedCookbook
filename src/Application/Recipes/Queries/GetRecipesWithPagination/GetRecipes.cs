using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Recipes.Queries.GetRecipesWithPagination;

public record GetRecipesQuery(Guid CookbookId, string? Search = null, int PageNumber = 1, int PageSize = 10)
    : IRequest<IResult>, ICookbookRequest;

public class GetRecipesWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetRecipesQuery, IResult>
{
    public async Task<IResult> Handle(GetRecipesQuery query, CancellationToken ct = default)
    {
        var page = await context.Recipes.QueryBriefDtos(query.CookbookId, query.PageNumber, query.PageSize, ct);
        return Results.Ok(page);
    }
}
