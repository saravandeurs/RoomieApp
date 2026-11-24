namespace RoomieApp.Model.Entities;

// One shared home. Roommates (Tenant) and chores (Chore) belong to a household.
public class Household
{
    public string HouseholdId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
}
