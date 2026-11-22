using System.Net;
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

    [Fact]
    public async Task GetChores_ReturnsOk_WithChoresFromDatabase()
    {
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
        // Act
        var response = await _client.GetAsync("/api/chore/DOES-NOT-EXIST");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostChore_ReturnsBadRequest_WhenPointsAreOutOfRange()
    {
        // Same test as we did by hand in Swagger: [ApiController] + the data annotations
        // reject it with 400 before the controller (and the database) is ever reached.
        // Arrange
        var invalid = new Chore { ChoreId = "C998", Description = "Test", RoomName = "Kitchen", Frequency = "Weekly", Points = 99 };

        // Act
        var response = await _client.PostAsJsonAsync("/api/chore", invalid);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Chore_CanBeCreated_Read_AndDeleted()
    {
        // A full round trip through the real database. It cleans up after itself.
        // Arrange
        var chore = new Chore { ChoreId = "C999", Description = "Integration test chore", RoomName = "Test room", Frequency = "Weekly", Points = 3 };

        try
        {
            // Act: create
            var created = await _client.PostAsJsonAsync("/api/chore", chore);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);

            // Assert: read it back from the database
            var saved = await _client.GetFromJsonAsync<Chore>("/api/chore/C999");
            Assert.NotNull(saved);
            Assert.Equal("Integration test chore", saved.Description);
            Assert.Equal(3, saved.Points);
        }
        finally
        {
            // Delete, even if an assert above failed, so the test chore never stays in the database
            await _client.DeleteAsync("/api/chore/C999");
        }

        // It is really gone
        var afterDelete = await _client.GetAsync("/api/chore/C999");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }
}
