namespace RoomieApp.Model.Entities;

// One line in the overview: "who does what, where and when"
// Combines schedule, tenant and chore, so we see names instead of ids.
public class ChoreAssignment
{
    public string ScheduleId { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string ChoreDescription { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
