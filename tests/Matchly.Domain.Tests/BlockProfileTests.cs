using Matchly.Domain;

namespace Matchly.Domain.Tests;

public class BlockProfileTests
{
    [Fact]
    public void User_can_block_another_profile()
    {
        var userA = new User();
        var userB = new User();

        userA.Block(userB);

        Assert.True(userA.HasBlocked(userB));
    }

    [Fact]
    public void User_cannot_block_themselves()
    {
        var userA = new User();

        Assert.Throws<InvalidOperationException>(() => userA.Block(userA));
    }

    [Fact]
    public void User_cannot_block_the_same_profile_twice()
    {
        var userA = new User();
        var userB = new User();

        userA.Block(userB);

        Assert.Throws<InvalidOperationException>(() => userA.Block(userB));
    }

    [Fact]
    public void A_blocked_profile_cannot_be_liked()
    {
        var userA = new User();
        var userB = new User();

        userA.Block(userB);

        Assert.Throws<InvalidOperationException>(() => userA.Like(userB));
    }

    [Fact]
    public void Blocking_removes_an_existing_like()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userA.Block(userB);

        Assert.False(userA.HasLiked(userB));
    }

    [Fact]
    public void Blocking_removes_a_match()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userB.Like(userA);

        Assert.True(userA.IsMatchedWith(userB));

        userA.Block(userB);

        Assert.False(userA.IsMatchedWith(userB));
    }

    [Fact]
    public void Blocking_is_directional()
    {
        var userA = new User();
        var userB = new User();

        userA.Block(userB);

        Assert.True(userA.HasBlocked(userB));
        Assert.False(userB.HasBlocked(userA));
    }
}
