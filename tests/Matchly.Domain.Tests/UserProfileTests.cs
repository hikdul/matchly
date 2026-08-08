using Matchly.Domain;

namespace Matchly.Domain.Tests;

public class UserProfileTests
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public void Create_generates_identifier_and_keeps_profile_information()
    {
        var birthDate = Today.AddYears(-30);

        var profile = UserProfile.Create("Ada", "Lovelace", birthDate, "Mathematician");

        Assert.NotEqual(Guid.Empty, profile.Id);
        Assert.Equal("Ada", profile.FirstName);
        Assert.Equal("Lovelace", profile.LastName);
        Assert.Equal(birthDate, profile.BirthDate);
        Assert.Equal("Mathematician", profile.Bio);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_requires_first_name(string? firstName)
    {
        Assert.Throws<InvalidOperationException>(() =>
            UserProfile.Create(firstName!, "Lovelace", Today.AddYears(-30), null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_requires_last_name(string? lastName)
    {
        Assert.Throws<InvalidOperationException>(() =>
            UserProfile.Create("Ada", lastName!, Today.AddYears(-30), null));
    }

    [Fact]
    public void Create_requires_birth_date()
    {
        Assert.Throws<InvalidOperationException>(() =>
            UserProfile.Create("Ada", "Lovelace", default, null));
    }

    [Fact]
    public void Create_rejects_user_younger_than_18()
    {
        var under18 = Today.AddYears(-18).AddDays(1);

        Assert.Throws<InvalidOperationException>(() =>
            UserProfile.Create("Ada", "Lovelace", under18, null));
    }

    [Fact]
    public void Create_accepts_user_who_is_exactly_18()
    {
        var adult = Today.AddYears(-18);

        var profile = UserProfile.Create("Ada", "Lovelace", adult, null);

        Assert.Equal(adult, profile.BirthDate);
    }

    [Fact]
    public void Create_allows_empty_bio()
    {
        var profile = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), "");

        Assert.Equal("", profile.Bio);
    }

    [Fact]
    public void Update_changes_profile_information()
    {
        var profile = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), "Mathematician");

        profile.Update("Grace", "Hopper", Today.AddYears(-40), "Admiral");

        Assert.Equal("Grace", profile.FirstName);
        Assert.Equal("Hopper", profile.LastName);
        Assert.Equal(Today.AddYears(-40), profile.BirthDate);
        Assert.Equal("Admiral", profile.Bio);
    }

    [Fact]
    public void Update_applies_domain_rules_to_new_values()
    {
        var profile = UserProfile.Create("Ada", "Lovelace", Today.AddYears(-30), null);

        Assert.Throws<InvalidOperationException>(() =>
            profile.Update("", "Lovelace", Today.AddYears(-30), null));
    }
}
