using Matchly.Application.Persistence;

namespace Matchly.Application.Users;

public sealed class DeleteUserCommandHandler
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        DeleteUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var deleted = await _users.DeleteAsync(command.Id, cancellationToken);

        if (!deleted)
        {
            return false;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
