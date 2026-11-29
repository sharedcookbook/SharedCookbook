namespace SharedCookbook.Application.Memberships.Queries.GetMembershipByCookbook;

internal static class GetByCookbookAndUserDbQuery
{
    extension(IQueryable<CookbookMembership> query)
    {
        internal Task<CookbookMembership?> GetByCookbookAndUser(
            Guid cookbookId,
            string userId,
            CancellationToken ct = default)
            => query
                .Where(membership => membership.CookbookId == cookbookId && membership.CreatedBy == userId)
                .SingleOrDefaultAsync(ct);
    }
}
