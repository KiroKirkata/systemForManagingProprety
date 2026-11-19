namespace Condominium.Models;

public record VotingViewModel(string Building, string Title, DateTimeOffset ClosesAt, string RuleDescription);
