namespace RoomieApp.Model.Entities;

// Én linje i oversigten: "hvem skal gøre hvad, hvor og hvornår"
// Samler data fra schedule, tenant og chore, så man ser navne i stedet for id'er.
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
