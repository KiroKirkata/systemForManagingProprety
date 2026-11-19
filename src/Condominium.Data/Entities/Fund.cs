using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Fund
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;
    [MaxLength(100)] public string Name { get; set; } = "";
}
