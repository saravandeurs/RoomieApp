namespace RoomieApp.Model.Entities;

// Status for én roomie: hvor mange opgaver er klaret, venter eller er forsinkede
public class TenantSummary
{
    public string TenantId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Overdue { get; set; }
}
