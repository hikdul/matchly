namespace Matchly.Api.Models;

public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string? Bio);
