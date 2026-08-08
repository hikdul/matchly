using Matchly.Domain;
using Matchly.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matchly.Infrastructure.Tests;

public class UserRepositoryTests
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public async Task Add_persists_user_that_can_be_retrieved()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), "Mathematician");

        await repository.AddAsync(user);
        await context.SaveChangesAsync();

        var retrieved = await repository.GetByIdAsync(user.Id);
        Assert.NotNull(retrieved);
        Assert.Equal(user.Id, retrieved.Id);
        Assert.Equal("Ada", retrieved.FirstName);
        Assert.Equal("Lovelace", retrieved.LastName);
        Assert.Equal(Today.AddYears(-30), retrieved.BirthDate);
        Assert.Equal("Mathematician", retrieved.Bio);
    }

    [Fact]
    public async Task GetById_returns_null_for_missing_user()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);

        var retrieved = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(retrieved);
    }

    [Fact]
    public async Task Update_persists_changes()
    {
        var databaseName = Guid.NewGuid().ToString();
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);

        await using (var context = CreateContext(databaseName))
        {
            var repository = new UserRepository(context);
            await repository.AddAsync(user);
            await context.SaveChangesAsync();
        }

        user.Update("Grace", "Hopper", Today.AddYears(-40), "Admiral");

        await using var updateContext = CreateContext(databaseName);
        var updateRepository = new UserRepository(updateContext);
        await updateRepository.UpdateAsync(user);
        await updateContext.SaveChangesAsync();

        var retrieved = await updateRepository.GetByIdAsync(user.Id);
        Assert.NotNull(retrieved);
        Assert.Equal("Grace", retrieved.FirstName);
        Assert.Equal("Hopper", retrieved.LastName);
        Assert.Equal(Today.AddYears(-40), retrieved.BirthDate);
        Assert.Equal("Admiral", retrieved.Bio);
    }

    [Fact]
    public async Task Delete_removes_user()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);
        await repository.AddAsync(user);
        await context.SaveChangesAsync();

        var deleted = await repository.DeleteAsync(user.Id);
        await context.SaveChangesAsync();

        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(user.Id));
    }

    [Fact]
    public async Task Delete_returns_false_for_missing_user()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);

        var deleted = await repository.DeleteAsync(Guid.NewGuid());

        Assert.False(deleted);
    }

    [Fact]
    public async Task UnitOfWork_saves_repository_changes()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);
        var unitOfWork = new UnitOfWork(context);
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);

        await repository.AddAsync(user);
        await unitOfWork.SaveChangesAsync();

        Assert.NotNull(await repository.GetByIdAsync(user.Id));
    }

    private static MatchlyDbContext CreateContext(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<MatchlyDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new MatchlyDbContext(options);
    }
}
