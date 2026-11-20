using System.ComponentModel.DataAnnotations;

namespace RoomieApp.Model.Entities;

// Server-side validation (L7)
public class Schedule
{
    [Required, StringLength(15)]
    public string ScheduleId { get; set; } = string.Empty;

    // Kan være null, fordi databasen bruger "on delete set null":
    // hvis en tenant eller chore slettes, bliver feltet sat til null her.
    [StringLength(15)]
    public string? TenantId { get; set; }

    [StringLength(20)]
    public string? ChoreId { get; set; }

    public DateOnly DueDate { get; set; }

    // Skal være en af: Pending, Completed, Overdue
    [Required, RegularExpression("^(Pending|Completed|Overdue)$",
        ErrorMessage = "Status must be Pending, Completed or Overdue.")]
    public string Status { get; set; } = "Pending";
}
