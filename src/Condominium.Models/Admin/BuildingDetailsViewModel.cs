namespace Condominium.Models;

public class BuildingDetailsViewModel
{
    public required BuildingRow Building { get; init; }
    public IReadOnlyList<ApartmentListItem> Apartments { get; init; } = [];
    public IReadOnlyList<FundRow> Funds { get; init; } = [];
    public decimal IdealShareTotal { get; init; }
}
