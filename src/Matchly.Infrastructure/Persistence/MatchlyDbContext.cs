using Microsoft.EntityFrameworkCore;

namespace Matchly.Infrastructure.Persistence;

public sealed class MatchlyDbContext : DbContext
{
    public MatchlyDbContext(DbContextOptions<MatchlyDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfileEntity> UserProfiles => Set<UserProfileEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new UserProfileEntityConfiguration());
        base.OnModelCreating(builder);
    }
}
