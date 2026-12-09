using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class GenerateFeesInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете сграда.")]
    [Display(Name = "Сграда")]
    public int BuildingId { get; set; }

    [Required(ErrorMessage = "Изберете месец.")]
    [RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$", ErrorMessage = "Месецът трябва да е във формат ГГГГ-ММ.")]
    [Display(Name = "Месец")]
    public string Period { get; set; } = "";

    [Range(1, 28, ErrorMessage = "Денят на падежа трябва да е между 1 и 28.")]
    [Display(Name = "Ден на падежа")]
    public int DueDay { get; set; } = 20;
}
