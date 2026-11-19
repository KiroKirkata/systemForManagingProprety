using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Apartment
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;
    [MaxLength(20)] public string Number { get; set; } = "";
    public int Floor { get; set; }
    public int ResidentCount { get; set; }
    public decimal IdealSharePercent { get; set; }
    public ICollection<Resident> Residents { get; set; } = new List<Resident>();
}
