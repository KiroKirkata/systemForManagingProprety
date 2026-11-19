namespace Condominium.Data;

public class BuildingManager
{
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
}
