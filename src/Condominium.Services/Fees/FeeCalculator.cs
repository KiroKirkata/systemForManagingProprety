using Condominium.Data;
using Condominium.Models;

namespace Condominium.Services.Fees;

// Context of the Strategy pattern: picks the strategy by the tariff's method and rounds the result.
public class FeeCalculator(IEnumerable<IFeeCalculationStrategy> strategies)
{
    private readonly Dictionary<TariffMethod, IFeeCalculationStrategy> byMethod = strategies.ToDictionary(s => s.Method);

    public decimal Calculate(Apartment apartment, Tariff tariff)
    {
        if (!byMethod.TryGetValue(tariff.Method, out var strategy))
            throw new BusinessRuleException($"Неподдържан начин на изчисление: {tariff.Method}.");
        return Money.Round(strategy.Calculate(apartment, tariff));
    }
}
