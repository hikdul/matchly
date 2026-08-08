namespace Matchly.Application.Users;

public sealed record CreateUserCommand(
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string? Bio);
