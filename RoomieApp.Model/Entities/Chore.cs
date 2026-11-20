using System.ComponentModel.DataAnnotations;

namespace RoomieApp.Model.Entities;

// Server-side validation (L7): same rules as the Angular form and the database constraints
public class Chore
{
    [Required, StringLength(20)]
    public string ChoreId { get; set; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 3)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string RoomName { get; set; } = string.Empty;

    // Must be one of: Daily, Weekly, Monthly, Yearly (also a check constraint in the database)
    [Required, RegularExpression("^(Daily|Weekly|Monthly|Yearly)$",
        ErrorMessage = "Frequency must be Daily, Weekly, Monthly or Yearly.")]
    public string Frequency { get; set; } = string.Empty;

    // How much work the chore is. Used to divide chores fairly.
    // Range 1-10: same rule as the Angular form and the check constraint in the database.
    [Range(1, 10, ErrorMessage = "Points must be between 1 and 10.")]
    public int Points { get; set; } = 1;
}
