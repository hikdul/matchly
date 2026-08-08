using Matchly.Domain;

namespace Matchly.Domain.Tests;

public class UnmatchProfileTests
{
    [Fact]
    public void User_can_remove_an_existing_like()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userA.RemoveLike(userB);

        Assert.False(userA.HasLiked(userB));
    }

    [Fact]
    public void Removing_a_like_removes_a_match()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userB.Like(userA);

        Assert.True(userA.IsMatchedWith(userB));

        userA.RemoveLike(userB);

        Assert.False(userA.IsMatchedWith(userB));
        Assert.False(userB.IsMatchedWith(userA));
    }

    [Fact]
    public void Removing_either_side_of_a_match_removes_the_match()
    {
        var userA = new User();
        var userB = new User();

        userA.Like(userB);
        userB.Like(userA);

        userB.RemoveLike(userA);

        Assert.False(userA.IsMatchedWith(userB));
        Assert.False(userB.IsMatchedWith(userA));
    }

    [Fact]
    public void Removing_a_non_existing_like_does_not_create_a_relationship()
    {
        var userA = new User();
        var userB = new User();

        userA.RemoveLike(userB);

        Assert.False(userA.HasLiked(userB));
        Assert.False(userA.IsMatchedWith(userB));
    }

    [Fact]
    public void User_cannot_remove_a_like_from_themselves()
    {
        var userA = new User();

        Assert.Throws<InvalidOperationException>(() => userA.RemoveLike(userA));
    }

    [Fact]
    public void Removing_one_like_does_not_affect_other_relationships()
    {
        var userA = new User();
        var userB = new User();
        var userC = new User();

        userA.Like(userB);
        userA.Like(userC);

        userA.RemoveLike(userB);

        Assert.False(userA.HasLiked(userB));
        Assert.True(userA.HasLiked(userC));
    }
}
