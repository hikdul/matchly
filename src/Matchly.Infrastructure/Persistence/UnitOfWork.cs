using Matchly.Application.Persistence;

namespace Matchly.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MatchlyDbContext _context;

    public UnitOfWork(MatchlyDbContext context)
    {
        _context = context;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
