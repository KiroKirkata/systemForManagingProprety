using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class BuildingInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(100, ErrorMessage = "Името е най-много 100 знака.")]
    [Display(Name = "Име / вход")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Въведете адрес.")]
    [StringLength(250, ErrorMessage = "Адресът е най-много 250 знака.")]
    [Display(Name = "Адрес")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Въведете валута.")]
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Валутата е код от 3 главни латински букви, напр. EUR.")]
    [Display(Name = "Валута")]
    public string Currency { get; set; } = "EUR";
}
