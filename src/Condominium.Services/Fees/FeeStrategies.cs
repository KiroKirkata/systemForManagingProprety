using Condominium.Data;

namespace Condominium.Services.Fees;

// Strategy pattern: each tariff method is a separate, interchangeable algorithm.
public interface IFeeCalculationStrategy
{
    TariffMethod Method { get; }
    decimal Calculate(Apartment apartment, Tariff tariff);
}

// Fixed amount per apartment.
public class PerApartmentFeeStrategy : IFeeCalculationStrategy
{
    public TariffMethod Method => TariffMethod.PerApartment;
    public decimal Calculate(Apartment apartment, Tariff tariff) => tariff.Rate;
}

// Rate multiplied by the number of people living in the apartment.
public class PerResidentFeeStrategy : IFeeCalculationStrategy
{
    public TariffMethod Method => TariffMethod.PerResident;
    public decimal Calculate(Apartment apartment, Tariff tariff) => tariff.Rate * apartment.ResidentCount;
}

// Rate for each 1% of ideal share (e.g. rate 1.00 and 12.5% => 12.50).
public class PerIdealShareFeeStrategy : IFeeCalculationStrategy
{
    public TariffMethod Method => TariffMethod.PerIdealShare;
    public decimal Calculate(Apartment apartment, Tariff tariff) => tariff.Rate * apartment.IdealSharePercent;
}
