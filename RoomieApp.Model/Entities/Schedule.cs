namespace RoomieApp.Model.Entities;

public class Schedule
{
    public string ScheduleId { get; set; } = string.Empty;

    // Can be null, because the database uses "on delete set null":
    // if a tenant or chore is deleted, this field becomes null.
    public string? TenantId { get; set; }
    public string? ChoreId { get; set; }

    public DateOnly DueDate { get; set; }

    // Must be one of: Pending, Completed, Overdue
    public string Status { get; set; } = "Pending";
}
