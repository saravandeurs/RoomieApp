namespace RoomieApp.Model.Entities;

public class Schedule
{
    public string ScheduleId { get; set; } = string.Empty;

    // Kan være null, fordi databasen bruger "on delete set null":
    // hvis en tenant eller chore slettes, bliver feltet sat til null her.
    public string? TenantId { get; set; }
    public string? ChoreId { get; set; }

    public DateOnly DueDate { get; set; }

    // Skal være en af: Pending, Completed, Overdue
    public string Status { get; set; } = "Pending";
}
