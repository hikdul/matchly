using Matchly.Application.Persistence;

namespace Matchly.Application.Users;

public sealed class UpdateUserCommandHandler
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto?> HandleAsync(
        UpdateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(command.Id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        user.Update(
            command.FirstName,
            command.LastName,
            command.BirthDate,
            command.Bio);

        await _users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.Bio);
    }
}
