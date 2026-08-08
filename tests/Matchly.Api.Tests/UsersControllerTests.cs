using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Matchly.Api.Tests;

public class UsersControllerTests
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public async Task Post_creates_a_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/users",
            new
            {
                firstName = "Ada",
                lastName = "Lovelace",
                birthDate = Today.AddYears(-30),
                bio = "Mathematician",
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(Guid.Empty, user.GetProperty("id").GetGuid());
        Assert.Equal("Ada", user.GetProperty("firstName").GetString());
        Assert.Equal("Lovelace", user.GetProperty("lastName").GetString());
        Assert.Equal("Mathematician", user.GetProperty("bio").GetString());
    }

    [Fact]
    public async Task Get_returns_an_existing_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();
        var created = await CreateUser(client);

        var response = await client.GetAsync($"/users/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(created.Id, user.GetProperty("id").GetGuid());
        Assert.Equal(created.FirstName, user.GetProperty("firstName").GetString());
    }

    [Fact]
    public async Task Get_returns_404_for_missing_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/users/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_updates_a_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();
        var created = await CreateUser(client);

        var response = await client.PutAsJsonAsync(
            $"/users/{created.Id}",
            new
            {
                firstName = "Grace",
                lastName = "Hopper",
                birthDate = Today.AddYears(-40),
                bio = "Admiral",
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Grace", user.GetProperty("firstName").GetString());
        Assert.Equal("Hopper", user.GetProperty("lastName").GetString());
        Assert.Equal("Admiral", user.GetProperty("bio").GetString());
    }

    [Fact]
    public async Task Put_returns_404_for_missing_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/users/{Guid.NewGuid()}",
            new
            {
                firstName = "Grace",
                lastName = "Hopper",
                birthDate = Today.AddYears(-40),
                bio = null as string,
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_a_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();
        var created = await CreateUser(client);

        var response = await client.DeleteAsync($"/users/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var getResponse = await client.GetAsync($"/users/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_returns_404_for_missing_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.DeleteAsync($"/users/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_rejects_invalid_request()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/users",
            new
            {
                firstName = "",
                lastName = "Lovelace",
                birthDate = Today.AddYears(-30),
                bio = null as string,
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_rejects_minor_user()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/users",
            new
            {
                firstName = "Ada",
                lastName = "Lovelace",
                birthDate = Today.AddYears(-17),
                bio = null as string,
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Response_does_not_expose_persistence_details()
    {
        await using var factory = new MatchlyWebApplicationFactory();
        var client = factory.CreateClient();
        var created = await CreateUser(client);

        var response = await client.GetAsync($"/users/{created.Id}");

        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        var properties = document.RootElement
            .EnumerateObject()
            .Select(property => property.Name)
            .ToHashSet();

        Assert.Equal(
            new HashSet<string> { "id", "firstName", "lastName", "birthDate", "bio" },
            properties);
    }

    private static async Task<CreatedUser> CreateUser(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/users",
            new
            {
                firstName = "Ada",
                lastName = "Lovelace",
                birthDate = Today.AddYears(-30),
                bio = "Mathematician",
            });

        response.EnsureSuccessStatusCode();
        var user = await response.Content.ReadFromJsonAsync<CreatedUser>();
        return user!;
    }

    private sealed record CreatedUser
    {
        public Guid Id { get; init; }

        public string FirstName { get; init; } = string.Empty;
    }
}
