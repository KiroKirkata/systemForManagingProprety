using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class TariffInputModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Изберете сграда.")]
    [Display(Name = "Сграда")]
    public int BuildingId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Изберете фонд.")]
    [Display(Name = "Фонд")]
    public int FundId { get; set; }

    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(100, ErrorMessage = "Името е най-много 100 знака.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = "";

    [Range(1, 3, ErrorMessage = "Изберете начин на изчисление.")]
    [Display(Name = "Начин на изчисление")]
    public int Method { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Ставката трябва да е по-голяма от 0.")]
    [Display(Name = "Ставка")]
    public decimal Rate { get; set; }

    [Required(ErrorMessage = "Въведете начална дата.")]
    [Display(Name = "В сила от")]
    public DateOnly? EffectiveFrom { get; set; }

    [Display(Name = "В сила до (по избор)")]
    public DateOnly? EffectiveTo { get; set; }
}
