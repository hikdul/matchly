namespace Matchly.Domain;

public sealed class User
{
  private readonly HashSet<User> _likedUsers = [];
  private readonly HashSet<User> _blockedUsers = [];

  public void Like(User target)
  {
    if (ReferenceEquals(this, target))
    {
      throw new InvalidOperationException(
          "A user cannot like themselves.");
    }

    if (HasBlocked(target))
    {
      throw new InvalidOperationException(
          "A user cannot like a blocked profile.");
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

  public void RemoveLike(User target)
  {
    if (ReferenceEquals(this, target))
    {
      throw new InvalidOperationException(
          "A user cannot remove a like from themselves.");
    }

    _likedUsers.Remove(target);
  }

  public bool IsMatchedWith(User target)
  {
    if (ReferenceEquals(this, target))
    {
      return false;
    }

    return HasLiked(target) && target.HasLiked(this);
  }

  public void Block(User target)
  {
    if (ReferenceEquals(this, target))
    {
      throw new InvalidOperationException(
          "A user cannot block themselves.");
    }

    if (!_blockedUsers.Add(target))
    {
      throw new InvalidOperationException(
          "A user cannot block the same profile twice.");
    }

    _likedUsers.Remove(target);
  }

  public bool HasBlocked(User target)
  {
    return _blockedUsers.Contains(target);
  }
}
