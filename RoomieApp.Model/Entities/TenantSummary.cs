namespace RoomieApp.Model.Entities;

// Status for one roommate: how many chores are completed, pending or overdue
public class TenantSummary
{
    public string TenantId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Overdue { get; set; }
}
