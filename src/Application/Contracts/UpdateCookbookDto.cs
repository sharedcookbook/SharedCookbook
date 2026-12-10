namespace SharedCookbook.Application.Contracts;

public sealed record UpdateCookbookDto
{
    public string? Title { get; init; }
    public string? Image { get; init; }
}
