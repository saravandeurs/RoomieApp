namespace RoomieApp.Model.Entities;

public class Chore
{
    public string ChoreId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;

    // Skal være en af: Daily, Weekly, Monthly, Yearly (styres af check-constraint i databasen)
    public string Frequency { get; set; } = string.Empty;
}
