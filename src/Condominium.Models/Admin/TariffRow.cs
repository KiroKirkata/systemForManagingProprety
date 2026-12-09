namespace Condominium.Models;

public record TariffRow(int Id, int BuildingId, string Building, string Fund, string Name, string MethodText, decimal Rate,
    DateOnly EffectiveFrom, DateOnly? EffectiveTo, string Currency);
