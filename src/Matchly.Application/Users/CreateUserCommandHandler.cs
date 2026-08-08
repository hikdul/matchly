using Matchly.Application.Persistence;
using Matchly.Domain;

namespace Matchly.Application.Users;

public sealed class CreateUserCommandHandler
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> HandleAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = UserProfile.Create(
            command.FirstName,
            command.LastName,
            command.BirthDate,
            command.Bio);

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.Bio);
    }
}
