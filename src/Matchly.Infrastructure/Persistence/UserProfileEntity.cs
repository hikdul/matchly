namespace Matchly.Infrastructure.Persistence;

public sealed class UserProfileEntity
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string? Bio { get; set; }
}
