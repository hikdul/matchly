using Matchly.Application.Persistence;
using Matchly.Application.Users;
using Matchly.Domain;

namespace Matchly.Application.Tests;

public class UserProfileUseCaseTests
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public async Task Create_user_persists_and_returns_created_profile()
    {
        var users = new FakeUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateUserCommandHandler(users, unitOfWork);
        var birthDate = Today.AddYears(-30);

        var result = await handler.HandleAsync(
            new CreateUserCommand("Ada", "Lovelace", birthDate, "Mathematician"));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("Lovelace", result.LastName);
        Assert.Equal(birthDate, result.BirthDate);
        Assert.Equal("Mathematician", result.Bio);
        Assert.True(users.Contains(result.Id));
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_user_rejects_invalid_domain_data()
    {
        var users = new FakeUserRepository();
        var handler = new CreateUserCommandHandler(users, new FakeUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(
                new CreateUserCommand("", "Lovelace", Today.AddYears(-30), null)));

        Assert.Empty(users.All());
    }

    [Fact]
    public async Task Get_user_returns_existing_profile()
    {
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);
        var users = new FakeUserRepository();
        await users.AddAsync(user);
        var handler = new GetUserQueryHandler(users);

        var result = await handler.HandleAsync(new GetUserQuery(user.Id));

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal("Ada", result.FirstName);
    }

    [Fact]
    public async Task Get_user_returns_null_for_missing_user()
    {
        var handler = new GetUserQueryHandler(new FakeUserRepository());

        var result = await handler.HandleAsync(new GetUserQuery(Guid.NewGuid()));

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_user_updates_profile()
    {
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);
        var users = new FakeUserRepository();
        await users.AddAsync(user);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new UpdateUserCommandHandler(users, unitOfWork);

        var result = await handler.HandleAsync(new UpdateUserCommand(
            user.Id, "Grace", "Hopper", Today.AddYears(-40), "Admiral"));

        Assert.NotNull(result);
        Assert.Equal("Grace", result.FirstName);
        Assert.Equal("Hopper", result.LastName);
        Assert.Equal(Today.AddYears(-40), result.BirthDate);
        Assert.Equal("Admiral", result.Bio);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Update_user_returns_null_for_missing_user()
    {
        var handler = new UpdateUserCommandHandler(
            new FakeUserRepository(),
            new FakeUnitOfWork());

        var result = await handler.HandleAsync(new UpdateUserCommand(
            Guid.NewGuid(), "Grace", "Hopper", Today.AddYears(-40), null));

        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_user_removes_user()
    {
        var user = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);
        var users = new FakeUserRepository();
        await users.AddAsync(user);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DeleteUserCommandHandler(users, unitOfWork);

        var result = await handler.HandleAsync(new DeleteUserCommand(user.Id));

        Assert.True(result);
        Assert.False(users.Contains(user.Id));
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_user_returns_false_for_missing_user()
    {
        var handler = new DeleteUserCommandHandler(
            new FakeUserRepository(),
            new FakeUnitOfWork());

        var result = await handler.HandleAsync(new DeleteUserCommand(Guid.NewGuid()));

        Assert.False(result);
    }
}

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, UserProfile> _users = [];

    public Task<UserProfile?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _users.TryGetValue(id, out var user) ? user : null);
    }

    public Task AddAsync(
        UserProfile user,
        CancellationToken cancellationToken = default)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        UserProfile user,
        CancellationToken cancellationToken = default)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.Remove(id));
    }

    public bool Contains(Guid id)
    {
        return _users.ContainsKey(id);
    }

    public IEnumerable<UserProfile> All()
    {
        return _users.Values;
    }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}
