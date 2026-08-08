using Matchly.Domain;

namespace Matchly.Infrastructure.Persistence;

internal static class UserProfileMapping
{
    public static UserProfileEntity ToEntity(UserProfile user)
    {
        return new UserProfileEntity
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            BirthDate = user.BirthDate,
            Bio = user.Bio,
        };
    }

    public static UserProfile ToDomain(UserProfileEntity entity)
    {
        return new UserProfile(
            entity.Id,
            entity.FirstName,
            entity.LastName,
            entity.BirthDate,
            entity.Bio);
    }
}
