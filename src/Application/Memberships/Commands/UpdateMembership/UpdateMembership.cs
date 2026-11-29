using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Memberships.Commands.UpdateMembership;

public sealed record UpdateMembershipCommand(Guid Id, MembershipTier Tier) : IRequest<IResult>;

public sealed class UpdateMembershipCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<UpdateMembershipCommand, IResult>
{
    public async Task<IResult> Handle(UpdateMembershipCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var membershipToUpdate = await context.CookbookMemberships.FirstOrDefaultAsync(membership => membership.Id == command.Id, ct);
        if (membershipToUpdate is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(membershipToUpdate.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.TryApplyTierUpdate(membershipToUpdate, command.Tier))
            return Results.Forbid();

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
