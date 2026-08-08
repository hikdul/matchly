using System.ComponentModel.DataAnnotations;

namespace Matchly.Api.Models;

public sealed record UpdateUserRequest(
    [Required] string FirstName,
    [Required] string LastName,
    DateOnly BirthDate,
    string? Bio);
