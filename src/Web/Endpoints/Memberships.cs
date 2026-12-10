using SharedCookbook.Application.Memberships.Commands.DeleteMembership;
using SharedCookbook.Application.Memberships.Commands.UpdateMembership;
using SharedCookbook.Application.Memberships.Queries.GetMembership;
using SharedCookbook.Application.Memberships.Queries.GetMembershipByCookbook;
using SharedCookbook.Application.Memberships.Queries.GetMembershipsWithPagination;

namespace SharedCookbook.Web.Endpoints;

public class Memberships : EndpointGroupBase
{
    public override string RoutePrefix => "/api/Cookbooks/{cookbookId}/Memberships";

    public override void Map(RouteGroupBuilder builder)
    {
        builder.MapGet(GetCurrentUser, pattern: "me")
            .RequireAuthorization()
            .Produces<MembershipDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapGet(GetById, pattern: "{id}")
            .RequireAuthorization()
            .Produces<MembershipDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapGet(List)
            .RequireAuthorization()
            .Produces<PaginatedList<MembershipDto>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapPut(Update, pattern: "{id}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapDelete(Delete, pattern: "{id}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> GetCurrentUser(
        ISender sender,
        [FromRoute] Guid cookbookId,
        CancellationToken ct = default) =>
        sender.Send(new GetMembershipByCookbookQuery(cookbookId), ct);

    private static Task<IResult> GetById(
        ISender sender,
        [AsParameters] GetMembershipQuery query,
        CancellationToken ct = default) =>
        sender.Send(query, ct);

    private static Task<IResult> List(
        ISender sender,
        [AsParameters] GetMembershipsWithPaginationQuery query,
        CancellationToken ct = default) => sender.Send(query, ct);

    private static Task<IResult> Update(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromRoute] Guid id,
        [FromBody] UpdateMembershipDto membership,
        CancellationToken ct = default) =>
        sender.Send(new UpdateMembershipCommand(cookbookId, id, membership.Tier), ct);

    private static Task<IResult> Delete(
        ISender sender,
        [FromRoute] Guid cookbookId,
        [FromRoute] Guid id,
        CancellationToken ct = default)
        => sender.Send(new DeleteMembershipCommand(cookbookId, id), ct);
}
