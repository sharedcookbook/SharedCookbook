using Microsoft.AspNetCore.Http;
using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Memberships.Commands.DeleteMembership;

public record DeleteMembershipCommand(Guid Id) : IRequest<IResult>;

public class DeleteMembershipCommandHandler(IApplicationDbContext context, IUser user)
    : IRequestHandler<DeleteMembershipCommand, IResult>
{
    public async Task<IResult> Handle(DeleteMembershipCommand request, CancellationToken ct = default)
    {
        // checks
        if (string.IsNullOrWhiteSpace(user.Id)) return Results.Unauthorized();

        var membershipToRemove = await context.CookbookMemberships.FirstOrDefaultAsync(membership => membership.Id == request.Id, ct);
        if (membershipToRemove is null) return Results.NotFound();

        var actorMembership = await context.CookbookMemberships.FindForUserAsync(membershipToRemove.CookbookId, user.Id, ct);
        if (actorMembership is null || !actorMembership.CanRemoveMember(membershipToRemove)) return Results.Forbid();

        // write
        context.CookbookMemberships.Remove(membershipToRemove);
        membershipToRemove.AddDomainEvent(new MembershipDeletedEvent(membershipToRemove));

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
