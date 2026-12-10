using SharedCookbook.Application.Common.Security;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Common.Behaviours;

public class CookbookAccessBehaviour<TRequest, TResponse>(
    IUser user,
    IApplicationDbContext context,
    CookbookContext cookbookContext) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct = default)
    {
        if (request is not ICookbookRequest cookbookRequest)
            return await next(ct);

        if (string.IsNullOrWhiteSpace(user.Id) || user.Id == Guid.Empty.ToString())
            throw new UnauthorizedAccessException();

        var membership = await context.CookbookMemberships.FindForUserAsync(cookbookRequest.CookbookId, user.Id, ct);
        if (membership is null)
            throw new NotFoundException(cookbookRequest.CookbookId.ToString(), nameof(Cookbook));

        cookbookContext.Set(membership);
        return await next(ct);
    }
}
