namespace SharedCookbook.Web.Infrastructure;

public abstract class EndpointGroupBase
{
    public virtual string? GroupName { get; }

    /// <summary>
    /// Defaults to <c>/api/{GroupName}</c>. Override for a resource owned by a cookbook,
    /// e.g. <c>/api/Cookbooks/{cookbookId}/Recipes</c>.
    /// </summary>
    public virtual string? RoutePrefix { get; }

    public abstract void Map(RouteGroupBuilder groupBuilder);
}
