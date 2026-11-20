using System.ComponentModel.DataAnnotations;

namespace RoomieApp.Model.Entities;

// Server-side validation (L7): the API checks these rules before the controller runs.
// Because the controllers have [ApiController], invalid data is rejected with 400 Bad Request automatically.
public class Tenant
{
    [Required, StringLength(15)]
    public string TenantId { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(50)]
    public string Email { get; set; } = string.Empty;

    public DateOnly MoveInDate { get; set; }
}
