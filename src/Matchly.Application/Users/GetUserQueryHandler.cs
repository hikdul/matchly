using Matchly.Application.Persistence;

namespace Matchly.Application.Users;

public sealed class GetUserQueryHandler
{
    private readonly IUserRepository _users;

    public GetUserQueryHandler(IUserRepository users)
    {
        _users = users;
    }

    public async Task<UserDto?> HandleAsync(
        GetUserQuery query,
        CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(query.Id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.Bio);
    }
}
