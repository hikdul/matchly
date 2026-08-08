using Matchly.Domain;

namespace Matchly.Domain.Tests;

public class LikeProfileTests
{
    [Fact]
    public void User_can_like_another_user()
    {
        var user = new User();
        var target = new User();

        user.Like(target);

        Assert.True(user.HasLiked(target));
    }

    [Fact]
    public void User_cannot_like_themselves()
    {
        var user = new User();

        Assert.Throws<InvalidOperationException>(() => user.Like(user));
    }

    [Fact]
    public void User_cannot_like_the_same_profile_twice()
    {
        var user = new User();
        var target = new User();

        user.Like(target);

        Assert.Throws<InvalidOperationException>(() => user.Like(target));
    }
}
