namespace Matchly.Application.Users;

public sealed record UpdateUserCommand(
    Guid Id,
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string? Bio);
