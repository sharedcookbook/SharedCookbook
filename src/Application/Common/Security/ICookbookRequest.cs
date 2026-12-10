namespace SharedCookbook.Application.Common.Security;

/// <summary>
/// A request that acts inside one cookbook. The cookbook-access behaviour rejects callers who are
/// not members of <see cref="CookbookId"/> before the handler runs. The handler still checks what
/// that membership may do, and loads any child row filtered by <see cref="CookbookId"/>.
/// </summary>
public interface ICookbookRequest
{
    Guid CookbookId { get; }
}
