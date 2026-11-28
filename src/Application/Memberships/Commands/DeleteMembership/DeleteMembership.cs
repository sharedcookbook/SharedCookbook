using SharedCookbook.Application.Memberships.Queries.FindForUser;

namespace SharedCookbook.Application.Memberships.Commands.DeleteMembership;

public record DeleteMembershipCommand(Guid Id) : IRequest;

public class DeleteMembershipCommandHandler(IApplicationDbContext context, IUser user) : IRequestHandler<DeleteMembershipCommand>
{
    public async Task Handle(DeleteMembershipCommand request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user.Id);

        var membershipToRemove = await context.CookbookMemberships.FindOrThrowAsync(request.Id, ct);
        var actorMembership = await context.CookbookMemberships.FindForUserAsync(membershipToRemove.CookbookId, user.Id, ct);

        if (actorMembership is null || !actorMembership.CanRemoveMember(membershipToRemove))
            throw new ForbiddenAccessException();

        context.CookbookMemberships.Remove(membershipToRemove);
        membershipToRemove.AddDomainEvent(new MembershipDeletedEvent(membershipToRemove));

        await context.SaveChangesAsync(ct);
    }
}
