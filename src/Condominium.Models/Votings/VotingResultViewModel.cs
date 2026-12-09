namespace Condominium.Models;

// Weights are percentages of the whole building (0-100).
public record VotingResultViewModel(decimal ForWeight, decimal AgainstWeight, decimal AbstainWeight, decimal Participation,
    bool QuorumReached, bool Accepted, int ApartmentsVoted, int ApartmentsTotal);
