using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class ExpenseInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете фонд.")]
    [Display(Name = "Фонд")]
    public int FundId { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Сумата трябва да е по-голяма от 0.")]
    [Display(Name = "Сума")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Въведете дата.")]
    [Display(Name = "Дата")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Въведете категория.")]
    [StringLength(100, ErrorMessage = "Категорията е най-много 100 знака.")]
    [Display(Name = "Категория")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Въведете описание.")]
    [StringLength(500, ErrorMessage = "Описанието е най-много 500 знака.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = "";
}
