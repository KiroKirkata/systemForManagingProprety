using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Issue
{
    public int Id { get; set; }
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;
    public string SubmittedById { get; set; } = "";
    public ApplicationUser SubmittedBy { get; set; } = null!;
    [MaxLength(150)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string Description { get; set; } = "";
    [MaxLength(500)] public string? PhotoPath { get; set; }
    public IssueStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
