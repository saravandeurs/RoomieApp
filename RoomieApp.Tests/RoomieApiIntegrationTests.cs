using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomieApp.Model.Entities;

// Integration tests for roommates, schedules, households and the overview (Lecture 9, slides 14-15).
// Same setup as ChoreApiIntegrationTests: the whole API runs in memory against the real database,
// so the repositories and the SQL are tested too. Every test that writes data deletes only the row
// it created itself, using the id the database gave it, so it never touches anyone else's data.
[Trait("Category", "Integration")]
public class RoomieApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RoomieApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private async Task LoginAsAdminAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "admin123" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
    }

    private record LoginResponse(string Token, string Username, string Role);

    // ---------- Roommates ----------

    [Fact]
    public async Task Tenant_CanBeCreated_Updated_AndDeleted()
    {
        await LoginAsAdminAsync();

        // Arrange
        // No id: the database creates it
        var tenant = new Tenant { Name = "Integration Test", Email = "test@roomie.dk", HouseholdId = "H001", MoveInDate = new DateOnly(2026, 1, 1) };
        string? newId = null;

        try
        {
            // Act: create, then read back
            var created = await _client.PostAsJsonAsync("/api/tenant", tenant);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);
            newId = (await created.Content.ReadFromJsonAsync<Tenant>())!.TenantId;
            Assert.False(string.IsNullOrEmpty(newId));
            var saved = await _client.GetFromJsonAsync<Tenant>($"/api/tenant/{newId}");
            Assert.NotNull(saved);
            Assert.Equal("H001", saved.HouseholdId);
            Assert.False(string.IsNullOrEmpty(saved.HouseholdName));   // the join with household works

            // Act: update the name
            tenant.TenantId = newId;
            tenant.Name = "Integration Test Updated";
            var updated = await _client.PutAsJsonAsync("/api/tenant", tenant);
            Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
            var afterUpdate = await _client.GetFromJsonAsync<Tenant>($"/api/tenant/{newId}");
            Assert.Equal("Integration Test Updated", afterUpdate!.Name);
        }
        finally
        {
            // Only clean up if the create really succeeded, so we never delete someone else's row
            if (newId != null)
            {
                await _client.DeleteAsync($"/api/tenant/{newId}");
            }
        }

        var afterDelete = await _client.GetAsync($"/api/tenant/{newId}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task PostTenant_ReturnsBadRequest_WhenHouseholdDoesNotExist()
    {
        await LoginAsAdminAsync();

        // Passes the controller's if-checks, but the database's foreign key rejects it
        var tenant = new Tenant { Name = "No Home", Email = "nohome@roomie.dk", HouseholdId = "H999", MoveInDate = new DateOnly(2026, 1, 1) };

        var response = await _client.PostAsJsonAsync("/api/tenant", tenant);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- Schedules ----------

    [Fact]
    public async Task Schedule_CanBeCreated_MarkedCompleted_AndDeleted()
    {
        await LoginAsAdminAsync();

        // Arrange: uses roommate T001 and chore C001 from database/roomiefun.sql
        var schedule = new Schedule { TenantId = "T001", ChoreId = "C001", DueDate = new DateOnly(2026, 12, 31), Status = "Pending" };
        string? newId = null;

        try
        {
            var created = await _client.PostAsJsonAsync("/api/schedule", schedule);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);
            newId = (await created.Content.ReadFromJsonAsync<Schedule>())!.ScheduleId;
            Assert.False(string.IsNullOrEmpty(newId));

            // The roommate's list now contains the new chore
            var forTenant = await _client.GetFromJsonAsync<List<Schedule>>("/api/schedule/tenant/T001");
            Assert.Contains(forTenant!, s => s.ScheduleId == newId);

            // Act: mark it as done
            var completed = await _client.PutAsync($"/api/schedule/{newId}/complete", null);
            Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
            var saved = await _client.GetFromJsonAsync<Schedule>($"/api/schedule/{newId}");
            Assert.Equal("Completed", saved!.Status);
        }
        finally
        {
            if (newId != null)
            {
                await _client.DeleteAsync($"/api/schedule/{newId}");
            }
        }

        var afterDelete = await _client.GetAsync($"/api/schedule/{newId}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    // ---------- Households and overview ----------

    [Fact]
    public async Task GetHouseholds_ReturnsBothHouseholds()
    {
        await LoginAsAdminAsync();

        var households = await _client.GetFromJsonAsync<List<Household>>("/api/household");

        Assert.Contains(households!, h => h.HouseholdId == "H001");
        Assert.Contains(households!, h => h.HouseholdId == "H002");
    }

    [Fact]
    public async Task GetOverview_FiltersOnStatus()
    {
        await LoginAsAdminAsync();

        var pending = await _client.GetFromJsonAsync<List<ChoreAssignment>>("/api/overview?status=Pending");
        var summary = await _client.GetAsync("/api/overview/summary");

        Assert.NotNull(pending);
        Assert.All(pending!, a => Assert.Equal("Pending", a.Status));
        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
    }
}
