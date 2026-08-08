using Matchly.Domain;

namespace Matchly.Application.Persistence;

public interface IUserRepository
{
    Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile user, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserProfile user, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
