namespace Condominium.Models;

public class UserEditModel
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public bool IsResident { get; set; }
    public bool IsManager { get; set; }
    public bool IsAdministrator { get; set; }
    public List<int> ManagedBuildingIds { get; set; } = [];
    public List<SelectOption> Buildings { get; set; } = [];
}
