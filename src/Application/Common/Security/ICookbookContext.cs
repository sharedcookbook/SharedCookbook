namespace SharedCookbook.Application.Common.Security;

/// <summary>
/// The signed-in user's membership in the cookbook named by the current <see cref="ICookbookRequest"/>.
/// </summary>
public interface ICookbookContext
{
    /// <summary>
    /// Tracked, so a handler can change it and save (ownership transfer demotes the caller).
    /// </summary>
    CookbookMembership Membership { get; }
}
