namespace Matchly.Domain;

public sealed class UserProfile
{
  public UserProfile(
      Guid id,
      string firstName,
      string lastName,
      DateOnly birthDate,
      string? bio)
  {
    Validate(firstName, lastName, birthDate);

    Id = id;
    FirstName = firstName;
    LastName = lastName;
    BirthDate = birthDate;
    Bio = bio;
  }

  public Guid Id { get; }

  public string FirstName { get; private set; }

  public string LastName { get; private set; }

  public DateOnly BirthDate { get; private set; }

  public string? Bio { get; private set; }

  public static UserProfile Create(
      string firstName,
      string lastName,
      DateOnly birthDate,
      string? bio)
  {
    return new UserProfile(Guid.NewGuid(), firstName, lastName, birthDate, bio);
  }

  public void Update(
      string firstName,
      string lastName,
      DateOnly birthDate,
      string? bio)
  {
    Validate(firstName, lastName, birthDate);

    FirstName = firstName;
    LastName = lastName;
    BirthDate = birthDate;
    Bio = bio;
  }

  private static void Validate(
      string firstName,
      string lastName,
      DateOnly birthDate)
  {
    if (string.IsNullOrWhiteSpace(firstName))
    {
      throw new InvalidOperationException(
          "A user profile requires a first name.");
    }

    if (string.IsNullOrWhiteSpace(lastName))
    {
      throw new InvalidOperationException(
          "A user profile requires a last name.");
    }

    if (birthDate == default)
    {
      throw new InvalidOperationException(
          "A user profile requires a birth date.");
    }

    var today = DateOnly.FromDateTime(DateTime.Today);
    var age = today.Year - birthDate.Year;
    if (birthDate > today.AddYears(-age))
    {
      age--;
    }

    if (age < 18)
    {
      throw new InvalidOperationException(
          "A user must be at least 18 years old.");
    }
  }
}
