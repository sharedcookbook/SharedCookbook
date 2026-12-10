using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Commands.UpdateMembership;

public sealed record UpdateMembershipCommand(Guid CookbookId, Guid Id, MembershipTier Tier)
    : IRequest<IResult>, ICookbookRequest;

public sealed class UpdateMembershipCommandHandler(IApplicationDbContext context, ICookbookContext cookbookContext)
    : IRequestHandler<UpdateMembershipCommand, IResult>
{
    public async Task<IResult> Handle(UpdateMembershipCommand command, CancellationToken ct = default)
    {
        var membershipToUpdate = await context.CookbookMemberships.FirstOrDefaultAsync(
            membership => membership.Id == command.Id && membership.CookbookId == command.CookbookId, ct);
        if (membershipToUpdate is null) return Results.NotFound();

        if (!cookbookContext.Membership.TryApplyTierUpdate(membershipToUpdate, command.Tier))
            return Results.Forbid();

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
