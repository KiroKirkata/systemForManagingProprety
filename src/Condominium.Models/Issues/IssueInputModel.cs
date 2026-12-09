using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class IssueInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете апартамент.")]
    [Display(Name = "Апартамент")]
    public int ApartmentId { get; set; }

    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Заглавието трябва да е между 3 и 150 знака.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Опишете проблема.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Описанието трябва да е между 10 и 2000 знака.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = "";
}
