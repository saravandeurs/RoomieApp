using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomieApp.Model.Entities;

// Integration tests (Lecture 9, slides 14-15): unlike the unit tests, nothing is mocked here.
// WebApplicationFactory starts the whole API in memory, and we send real HTTP requests through
// routing -> controller -> validation -> repository -> the real PostgreSQL database (Supabase).
//
// They need the connection string from User Secrets, so they only run on a machine that has it.
// Run only the unit tests with:  dotnet test --filter "Category!=Integration"
[Trait("Category", "Integration")]
public class ChoreApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ChoreApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    // The API is protected with [Authorize] (Lecture 10), so the tests log in first,
    // like the Angular app does, and send the JWT token in the Authorization header.
    private async Task LoginAsAdminAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "admin123" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
    }

    private record LoginResponse(string Token, string Username, string Role);

    // ---------- Security (Lecture 10) ----------

    [Fact]
    public async Task GetChores_ReturnsUnauthorized_WithoutToken()
    {
        // Act: no login first
        var response = await _client.GetAsync("/api/chore");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithWrongPassword()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "wrong" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- Chores ----------

    [Fact]
    public async Task GetChores_ReturnsOk_WithChoresFromDatabase()
    {
        await LoginAsAdminAsync();

        // Act
        var response = await _client.GetAsync("/api/chore");

        // Assert
        response.EnsureSuccessStatusCode();   // same as on the L9 slide: fails unless 2xx
        var chores = await response.Content.ReadFromJsonAsync<List<Chore>>();
        Assert.NotNull(chores);
        Assert.NotEmpty(chores);   // the test data from database/roomiefun.sql
    }

    [Fact]
    public async Task GetChore_ReturnsNotFound_ForUnknownId()
    {
        await LoginAsAdminAsync();

        // Act
        var response = await _client.GetAsync("/api/chore/DOES-NOT-EXIST");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostChore_ReturnsBadRequest_WhenPointsAreOutOfRange()
    {
        await LoginAsAdminAsync();

        // Same test as we did by hand in Swagger: [ApiController] + the data annotations
        // reject it with 400 before the controller (and the database) is ever reached.
        // Arrange
        var invalid = new Chore { Description = "Test", RoomName = "Kitchen", Frequency = "Weekly", Points = 99 };

        // Act
        var response = await _client.PostAsJsonAsync("/api/chore", invalid);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Chore_CanBeCreated_Read_AndDeleted()
    {
        await LoginAsAdminAsync();

        // A full round trip through the real database. It cleans up after itself.
        // Arrange
        var chore = new Chore { Description = "Integration test chore", RoomName = "Test room", Frequency = "Weekly", Points = 3, HouseholdId = "H001" };

        string? newId = null;

        try
        {
            // Act: create
            var created = await _client.PostAsJsonAsync("/api/chore", chore);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);
            newId = (await created.Content.ReadFromJsonAsync<Chore>())!.ChoreId;
            Assert.False(string.IsNullOrEmpty(newId));

            // Assert: read it back from the database
            var saved = await _client.GetFromJsonAsync<Chore>($"/api/chore/{newId}");
            Assert.NotNull(saved);
            Assert.Equal("Integration test chore", saved.Description);
            Assert.Equal(3, saved.Points);
        }
        finally
        {
            // Delete, even if an assert above failed, but only the chore this test created itself
            if (newId != null)
            {
                await _client.DeleteAsync($"/api/chore/{newId}");
            }
        }

        // It is really gone
        var afterDelete = await _client.GetAsync($"/api/chore/{newId}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }
}
