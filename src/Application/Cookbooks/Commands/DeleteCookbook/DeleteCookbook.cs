using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Cookbooks.Commands.DeleteCookbook;

public record DeleteCookbookCommand(Guid Id) : IRequest<IResult>;

public class DeleteCookbookCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<DeleteCookbookCommand, IResult>
{
    public async Task<IResult> Handle(DeleteCookbookCommand command, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var cookbook = await context.Cookbooks.FirstOrDefaultAsync(cookbook => cookbook.Id == command.Id, ct);
        if (cookbook is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(cookbook.Id, user.Id, ct);
        if (actorMembership is null || !actorMembership.IsOwner) return Results.Forbid();

        // write
        context.Cookbooks.Remove(cookbook);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
