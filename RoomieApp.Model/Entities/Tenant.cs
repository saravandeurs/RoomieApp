namespace RoomieApp.Model.Entities;

public class Tenant
{
    public string TenantId { get; set; } = string.Empty;
    public string HouseholdId { get; set; } = string.Empty;
    // Only filled when reading (join with household), so the app can show the name
    public string? HouseholdName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly MoveInDate { get; set; }
}
