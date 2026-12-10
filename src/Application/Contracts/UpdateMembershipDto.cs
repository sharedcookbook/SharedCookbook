namespace SharedCookbook.Application.Contracts;

public sealed record UpdateMembershipDto
{
    public required MembershipTier Tier { get; init; }
}
