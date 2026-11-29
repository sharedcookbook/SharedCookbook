using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Common.Performance;

namespace SharedCookbook.Application.Users.Commands.UpdateUser;

[LongRunningRequest(LongRunningRequestCategory.DataPropagation)]
public record UpdateUserCommand(string DisplayName) : IRequest<IResult>;

public class UpdateUserCommandHandler(
    IIdentityService service,
    IDisplayNamePropagation propagation,
    IUser user)
    : IRequestHandler<UpdateUserCommand, IResult>
{
    public async Task<IResult> Handle(UpdateUserCommand request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var displayName = request.DisplayName.Trim();
        var result = await service.UpdateUserAsync(user.Id, displayName, ct);

        if (!result.Succeeded) return Results.BadRequest();

        await propagation.PropagateAsync(user.Id, displayName, ct);
        return Results.NoContent();
    }
}
