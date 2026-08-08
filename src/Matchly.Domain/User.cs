namespace Matchly.Domain;

public sealed class User
{
    private readonly HashSet<User> _likedUsers = [];

    public void Like(User target)
    {
        if (ReferenceEquals(this, target))
        {
            throw new InvalidOperationException(
                "A user cannot like themselves.");
        }

        if (!_likedUsers.Add(target))
        {
            throw new InvalidOperationException(
                "A user cannot like the same profile twice.");
        }
    }

    public bool HasLiked(User target)
    {
        return _likedUsers.Contains(target);
    }
}
