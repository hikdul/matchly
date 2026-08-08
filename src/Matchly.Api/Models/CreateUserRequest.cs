using System.ComponentModel.DataAnnotations;

namespace Matchly.Api.Models;

public sealed record CreateUserRequest(
    [Required] string FirstName,
    [Required] string LastName,
    DateOnly BirthDate,
    string? Bio);
