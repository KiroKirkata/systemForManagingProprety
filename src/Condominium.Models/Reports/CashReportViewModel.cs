namespace Condominium.Models;

public class CashReportViewModel
{
    public int BuildingId { get; init; }
    public string Building { get; init; } = "";
    public string Currency { get; init; } = "EUR";
    public int Year { get; init; }
    public IReadOnlyList<SelectOption> Buildings { get; init; } = [];
    public IReadOnlyList<FundBalanceRow> Funds { get; init; } = [];
    public decimal UnallocatedCredit { get; init; }
    public IReadOnlyList<MonthlyCashRow> Months { get; init; } = [];
    public IReadOnlyList<ApartmentListItem> Apartments { get; init; } = [];
}
