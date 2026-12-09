namespace Condominium.Models;

public class IssueDetailsViewModel
{
    public required IssueRow Issue { get; init; }
    public string Description { get; init; } = "";
    public bool CanManage { get; init; }
    public IReadOnlyList<SelectOption> NextStatuses { get; init; } = [];
}
