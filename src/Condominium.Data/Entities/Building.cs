using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Building
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(250)] public string Address { get; set; } = "";
    [MaxLength(3)] public string Currency { get; set; } = "EUR";
}
