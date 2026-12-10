using Condominium.Data;
using Condominium.Models;

namespace Condominium.Services.Votings;

// Pure calculation of a voting result.
// Quorum: the weight of all cast votes (for + against + abstain) must be at least QuorumPercent of the building.
// Majority: the "for" weight must be MORE than MajorityPercent of the represented (cast) weight.
public static class VotingResultCalculator
{
    public static VotingResultViewModel Calculate(IEnumerable<(VoteChoice Choice, decimal Weight)> votes,
        decimal quorumPercent, decimal majorityPercent, int apartmentsTotal)
    {
        var list = votes.ToList();
        decimal Sum(VoteChoice c) => list.Where(v => v.Choice == c).Sum(v => v.Weight);
        var forWeight = Sum(VoteChoice.For);
        var against = Sum(VoteChoice.Against);
        var abstain = Sum(VoteChoice.Abstain);
        var participation = forWeight + against + abstain;
        var quorum = list.Count > 0 && participation >= quorumPercent;
        var accepted = quorum && participation > 0 && forWeight * 100m / participation > majorityPercent;
        return new VotingResultViewModel(forWeight, against, abstain, participation, quorum, accepted, list.Count, apartmentsTotal);
    }

    public static string Summary(VotingResultViewModel r)
        => $"{(r.Accepted ? "Решението е прието" : "Решението не е прието")}: за {r.ForWeight:F2}%, против {r.AgainstWeight:F2}%, " +
           $"въздържал се {r.AbstainWeight:F2}%, участие {r.Participation:F2}% ({(r.QuorumReached ? "има кворум" : "няма кворум")}).";
}
