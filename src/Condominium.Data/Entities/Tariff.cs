using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Tariff
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public int FundId { get; set; }
    public Fund Fund { get; set; } = null!;
    [MaxLength(100)] public string Name { get; set; } = "";
    public TariffMethod Method { get; set; }
    public decimal Rate { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}
