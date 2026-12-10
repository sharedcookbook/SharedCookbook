using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Cookbooks.Commands.DeleteCookbook;

public record DeleteCookbookCommand(Guid CookbookId) : IRequest<IResult>, ICookbookRequest;

public class DeleteCookbookCommandHandler(IApplicationDbContext context, ICookbookContext cookbookContext)
    : IRequestHandler<DeleteCookbookCommand, IResult>
{
    public async Task<IResult> Handle(DeleteCookbookCommand command, CancellationToken ct = default)
    {
        // checks
        if (!cookbookContext.Membership.IsOwner) return Results.Forbid();

        var cookbook = await context.Cookbooks.FirstOrDefaultAsync(cookbook => cookbook.Id == command.CookbookId, ct);
        if (cookbook is null) return Results.NotFound();

        // write
        context.Cookbooks.Remove(cookbook);

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
