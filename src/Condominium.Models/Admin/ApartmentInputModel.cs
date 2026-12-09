using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class ApartmentInputModel
{
    public int Id { get; set; }
    [Range(1, int.MaxValue)] public int BuildingId { get; set; }

    [Required(ErrorMessage = "Въведете номер.")]
    [StringLength(20, ErrorMessage = "Номерът е най-много 20 знака.")]
    [Display(Name = "Номер")]
    public string Number { get; set; } = "";

    [Range(-5, 200, ErrorMessage = "Етажът трябва да е между -5 и 200.")]
    [Display(Name = "Етаж")]
    public int Floor { get; set; }

    [Range(0, 50, ErrorMessage = "Броят живущи трябва да е между 0 и 50.")]
    [Display(Name = "Брой живущи")]
    public int ResidentCount { get; set; }

    [Range(typeof(decimal), "0.000001", "100", ErrorMessage = "Идеалните части трябва да са над 0 и до 100%.")]
    [Display(Name = "Идеални части, %")]
    public decimal IdealSharePercent { get; set; }
}
