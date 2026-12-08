using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Voting
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;
    [MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(1000)] public string RuleDescription { get; set; } = "";
    public DateTimeOffset OpensAt { get; set; }
    public DateTimeOffset ClosesAt { get; set; }
    public bool IsClosed { get; set; }
    public decimal QuorumPercent { get; set; }
    public decimal MajorityPercent { get; set; }
    public VoteWeightMethod WeightMethod { get; set; } = VoteWeightMethod.IdealShare;
    // Filled once, when the voting is closed after its deadline.
    [MaxLength(500)] public string? ResultSummary { get; set; }
    public string? CreatedById { get; set; }
}
