using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomieApp.Model.Entities;

// Integration tests for roommates, schedules, households and the overview (Lecture 9, slides 14-15).
// Same setup as ChoreApiIntegrationTests: the whole API runs in memory against the real database,
// so the repositories and the SQL are tested too. Every test that writes data deletes it again.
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
        var tenant = new Tenant { TenantId = "T999", Name = "Integration Test", Email = "test@roomie.dk", HouseholdId = "H001", MoveInDate = new DateOnly(2026, 1, 1) };

        try
        {
            // Act: create, then read back
            var created = await _client.PostAsJsonAsync("/api/tenant", tenant);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);
            var saved = await _client.GetFromJsonAsync<Tenant>("/api/tenant/T999");
            Assert.NotNull(saved);
            Assert.Equal("H001", saved.HouseholdId);
            Assert.False(string.IsNullOrEmpty(saved.HouseholdName));   // the join with household works

            // Act: update the name
            tenant.Name = "Integration Test Updated";
            var updated = await _client.PutAsJsonAsync("/api/tenant", tenant);
            Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
            var afterUpdate = await _client.GetFromJsonAsync<Tenant>("/api/tenant/T999");
            Assert.Equal("Integration Test Updated", afterUpdate!.Name);
        }
        finally
        {
            await _client.DeleteAsync("/api/tenant/T999");
        }

        var afterDelete = await _client.GetAsync("/api/tenant/T999");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task PostTenant_ReturnsBadRequest_WhenHouseholdDoesNotExist()
    {
        await LoginAsAdminAsync();

        // Passes the controller's if-checks, but the database's foreign key rejects it
        var tenant = new Tenant { TenantId = "T998", Name = "No Home", Email = "nohome@roomie.dk", HouseholdId = "H999", MoveInDate = new DateOnly(2026, 1, 1) };

        var response = await _client.PostAsJsonAsync("/api/tenant", tenant);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- Schedules ----------

    [Fact]
    public async Task Schedule_CanBeCreated_MarkedCompleted_AndDeleted()
    {
        await LoginAsAdminAsync();

        // Arrange: uses roommate T001 and chore C001 from database/roomiefun.sql
        var schedule = new Schedule { ScheduleId = "S999", TenantId = "T001", ChoreId = "C001", DueDate = new DateOnly(2026, 12, 31), Status = "Pending" };

        try
        {
            var created = await _client.PostAsJsonAsync("/api/schedule", schedule);
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);

            // The roommate's list now contains the new chore
            var forTenant = await _client.GetFromJsonAsync<List<Schedule>>("/api/schedule/tenant/T001");
            Assert.Contains(forTenant!, s => s.ScheduleId == "S999");

            // Act: mark it as done
            var completed = await _client.PutAsync("/api/schedule/S999/complete", null);
            Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
            var saved = await _client.GetFromJsonAsync<Schedule>("/api/schedule/S999");
            Assert.Equal("Completed", saved!.Status);
        }
        finally
        {
            await _client.DeleteAsync("/api/schedule/S999");
        }

        var afterDelete = await _client.GetAsync("/api/schedule/S999");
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
