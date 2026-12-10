using Microsoft.AspNetCore.Http;

namespace SharedCookbook.Application.Memberships.Commands.DeleteMembership;

public record DeleteMembershipCommand(Guid CookbookId, Guid Id) : IRequest<IResult>, ICookbookRequest;

public class DeleteMembershipCommandHandler(IApplicationDbContext context, ICookbookContext cookbookContext)
    : IRequestHandler<DeleteMembershipCommand, IResult>
{
    public async Task<IResult> Handle(DeleteMembershipCommand request, CancellationToken ct = default)
    {
        // checks
        var membershipToRemove = await context.CookbookMemberships.FirstOrDefaultAsync(
            membership => membership.Id == request.Id && membership.CookbookId == request.CookbookId, ct);
        if (membershipToRemove is null) return Results.NotFound();

        if (!cookbookContext.Membership.CanRemoveMember(membershipToRemove)) return Results.Forbid();

        // write
        context.CookbookMemberships.Remove(membershipToRemove);
        membershipToRemove.AddDomainEvent(new MembershipDeletedEvent(membershipToRemove));

        await context.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
