using Matchly.Application.Persistence;
using Matchly.Domain;
using Microsoft.EntityFrameworkCore;

namespace Matchly.Infrastructure.Persistence;

public sealed class UserRepository : IUserRepository
{
    private readonly MatchlyDbContext _context;

    public UserRepository(MatchlyDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfile?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);

        return entity is null ? null : UserProfileMapping.ToDomain(entity);
    }

    public async Task AddAsync(
        UserProfile user,
        CancellationToken cancellationToken = default)
    {
        await _context.UserProfiles.AddAsync(
            UserProfileMapping.ToEntity(user),
            cancellationToken);
    }

    public Task UpdateAsync(
        UserProfile user,
        CancellationToken cancellationToken = default)
    {
        _context.UserProfiles.Update(UserProfileMapping.ToEntity(user));
        return Task.CompletedTask;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.UserProfiles.FindAsync([id], cancellationToken);

        if (entity is null)
        {
            return false;
        }

        _context.UserProfiles.Remove(entity);
        return true;
    }
}
