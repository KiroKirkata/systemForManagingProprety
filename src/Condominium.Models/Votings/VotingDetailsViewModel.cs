namespace Condominium.Models;

public class VotingDetailsViewModel
{
    public required VotingRow Voting { get; init; }
    public string RuleDescription { get; init; } = "";
    public decimal QuorumPercent { get; init; }
    public decimal MajorityPercent { get; init; }
    public string WeightMethodText { get; init; } = "";
    public required VotingResultViewModel Result { get; init; }
    public string? ResultSummary { get; init; }
    public bool IsOpenForVoting { get; init; }
    public IReadOnlyList<VoterApartment> MyApartments { get; init; } = [];
}
