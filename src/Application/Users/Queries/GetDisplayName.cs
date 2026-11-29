using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Users.Queries;

public record GetDisplayNameQuery : IRequest<IResult>;

public class GetDisplayNameQueryHandler(IUser user, IIdentityService identityService)
    : IRequestHandler<GetDisplayNameQuery, IResult>
{
    public async Task<IResult> Handle(GetDisplayNameQuery query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var name = await identityService.GetDisplayNameAsync(user.Id, ct) ?? "";
        return Results.Ok(new DisplayNameDto(name));
    }
}
