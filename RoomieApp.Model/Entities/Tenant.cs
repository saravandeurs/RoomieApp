namespace RoomieApp.Model.Entities;

public class Tenant
{
    public string TenantId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly MoveInDate { get; set; }
}
