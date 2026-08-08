namespace Matchly.Application.Users;

public sealed record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string? Bio);
