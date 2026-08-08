using Matchly.Domain;

namespace Matchly.Domain.Tests;

public class CreateMatchTests
{
    [Fact]
    public void Reciprocal_likes_create_match()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userB.Like(userA);

        Assert.True(userA.IsMatchedWith(userB));
        Assert.True(userB.IsMatchedWith(userA));
    }

    [Fact]
    public void One_way_like_does_not_create_match()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);

        Assert.False(userA.IsMatchedWith(userB));
    }

    [Fact]
    public void User_cannot_match_with_themselves()
    {
        var userA = new User();

        Assert.False(userA.IsMatchedWith(userA));
    }

    [Fact]
    public void Duplicate_mutual_likes_do_not_create_multiple_matches()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userB.Like(userA);

        Assert.True(userA.IsMatchedWith(userB));
        Assert.True(userB.IsMatchedWith(userA));

        Assert.Throws<InvalidOperationException>(() => userA.Like(userB));
        Assert.Throws<InvalidOperationException>(() => userB.Like(userA));
    }
}
