namespace Condominium.Models;

public class DashboardViewModel
{
    public string DisplayName { get; init; } = "";
    public IReadOnlyList<ApartmentListItem> Apartments { get; init; } = [];
    public decimal TotalBalance { get; init; }
    public decimal TotalOverdue { get; init; }
    public int OpenIssues { get; init; }
    public int ActiveVotings { get; init; }
    public int UnreadNotifications { get; init; }
    public int PendingLinks { get; init; }
    public IReadOnlyList<MonthlyCashRow> CashThisYear { get; init; } = [];
}
