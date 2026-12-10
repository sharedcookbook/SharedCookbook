using SharedCookbook.Application.Cookbooks.Commands.CreateCookbook;
using SharedCookbook.Application.Cookbooks.Commands.DeleteCookbook;
using SharedCookbook.Application.Cookbooks.Commands.UpdateCookbook;
using SharedCookbook.Application.Cookbooks.Queries.GetCookbooksWithPagination;

namespace SharedCookbook.Web.Endpoints;

public class Cookbooks : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder builder)
    {
        builder.MapGet(List)
            .RequireAuthorization()
            .Produces<PaginatedList<CookbookBriefDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem();

        builder.MapPost(Create)
            .RequireAuthorization()
            .Produces<Guid>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem();

        builder.MapPut(Update, pattern: "{cookbookId}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapDelete(Delete, pattern: "{cookbookId}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<PaginatedList<CookbookBriefDto>> List(
        ISender sender,
        [AsParameters] GetCookbooksWithPaginationQuery query,
        CancellationToken ct = default) => sender.Send(query, ct);

    private static Task<IResult> Create(
        ISender sender,
        [FromBody] CreateCookbookCommand command,
        CancellationToken ct = default) => sender.Send(command, ct);

    private static Task<IResult> Update(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromBody] UpdateCookbookDto cookbook,
        CancellationToken ct = default) =>
        sender.Send(new UpdateCookbookCommand(cookbookId, cookbook.Title, cookbook.Image), ct);

    private static Task<IResult> Delete(ISender sender, [FromRoute] Guid cookbookId, CancellationToken ct = default)
        => sender.Send(new DeleteCookbookCommand(cookbookId), ct);
}
