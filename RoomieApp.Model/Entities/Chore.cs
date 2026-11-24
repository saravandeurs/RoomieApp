namespace RoomieApp.Model.Entities;

public class Chore
{
    public string ChoreId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;

    // Must be one of: Daily, Weekly, Monthly, Yearly (enforced by a check constraint in the database)
    public string Frequency { get; set; } = string.Empty;

    // How much work the chore is. Used to divide chores fairly.
    public int Points { get; set; } = 1;

    public string HouseholdId { get; set; } = string.Empty;
    // Only filled when reading (join with household), so the app can show the name
    public string? HouseholdName { get; set; }
}