using Condominium.Data;

namespace Condominium.Services.Votings;

// Strategy pattern for the weight of one apartment's vote, as a percentage of the whole building.
public interface IVoteWeightStrategy
{
    VoteWeightMethod Method { get; }
    decimal WeightPercent(Apartment apartment, IReadOnlyCollection<Apartment> building);
}

// Weight proportional to the apartment's ideal share (normalised in case the shares do not sum to exactly 100%).
public class IdealShareVoteWeight : IVoteWeightStrategy
{
    public VoteWeightMethod Method => VoteWeightMethod.IdealShare;
    public decimal WeightPercent(Apartment apartment, IReadOnlyCollection<Apartment> building)
    {
        var total = building.Sum(a => a.IdealSharePercent);
        return total <= 0 ? 0 : Math.Round(apartment.IdealSharePercent / total * 100m, 6, MidpointRounding.AwayFromZero);
    }
}

// Every apartment weighs the same.
public class EqualVoteWeight : IVoteWeightStrategy
{
    public VoteWeightMethod Method => VoteWeightMethod.EqualPerApartment;
    public decimal WeightPercent(Apartment apartment, IReadOnlyCollection<Apartment> building)
        => building.Count == 0 ? 0 : Math.Round(100m / building.Count, 6, MidpointRounding.AwayFromZero);
}

public class VoteWeightCalculator(IEnumerable<IVoteWeightStrategy> strategies)
{
    private readonly Dictionary<VoteWeightMethod, IVoteWeightStrategy> byMethod = strategies.ToDictionary(s => s.Method);

    public decimal WeightPercent(VoteWeightMethod method, Apartment apartment, IReadOnlyCollection<Apartment> building)
        => byMethod.TryGetValue(method, out var s) ? s.WeightPercent(apartment, building)
            : throw new BusinessRuleException("Неподдържан начин за тежест на гласа.");
}
