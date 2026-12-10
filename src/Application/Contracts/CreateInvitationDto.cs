namespace SharedCookbook.Application.Contracts;

public sealed record CreateInvitationDto
{
    public required string Email { get; init; }
}
