namespace SharedCookbook.Application.Common.Security;

/// <inheritdoc cref="ICookbookContext"/>
public sealed class CookbookContext : ICookbookContext
{
    private CookbookMembership? _membership;

    public CookbookMembership Membership =>
        _membership ?? throw new InvalidOperationException("Cookbook access has not been established for this request.");

    internal void Set(CookbookMembership membership) => _membership = membership;
}
