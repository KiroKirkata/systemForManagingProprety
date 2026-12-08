using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    [MaxLength(500)] public string Message { get; set; } = "";
    // Optional relative link inside the application, e.g. /Issues/Details/5.
    [MaxLength(300)] public string? Link { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public bool IsRead { get; set; }
}
