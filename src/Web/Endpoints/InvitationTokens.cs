using SharedCookbook.Application.InvitationTokens.Commands.CreateInvitationToken;
using SharedCookbook.Application.InvitationTokens.Commands.UpdateInvitationToken;
using SharedCookbook.Application.InvitationTokens.Queries.GetInvitationToken;

namespace SharedCookbook.Web.Endpoints;

public class InvitationTokens : EndpointGroupBase
{
    /// <summary>
    /// Preview and redeem are scoped to whoever holds the link; minting is scoped to a cookbook.
    /// </summary>
    public override string? RoutePrefix => "/api";

    public override void Map(RouteGroupBuilder builder)
    {
        builder.MapGet(Single, pattern: "InvitationTokens/{token}")
            .RequireAuthorization()
            .Produces<InvitationDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapPost(Create, pattern: "Cookbooks/{cookbookId}/InvitationTokens")
            .RequireAuthorization()
            .Produces<InvitationTokenDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        builder.MapPut(Update, pattern: "InvitationTokens/{token}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> Single(
        ISender sender,
        [FromRoute] string token,
        CancellationToken ct = default) =>
        sender.Send(new GetInvitationTokenQuery(token), ct);

    private static Task<IResult> Create(
        ISender sender,
        [FromRoute] Guid cookbookId,
        CancellationToken ct = default) =>
        sender.Send(new CreateInvitationTokenCommand(cookbookId), ct);

    private static Task<IResult> Update(
        ISender sender,
        [FromRoute] string token,
        [FromBody] UpdateInvitationTokenCommand command,
        CancellationToken ct = default) =>
        sender.Send(command, ct);
}
