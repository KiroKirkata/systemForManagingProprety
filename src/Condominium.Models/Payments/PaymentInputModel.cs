using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class PaymentInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете апартамент.")]
    [Display(Name = "Апартамент")]
    public int ApartmentId { get; set; }

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Сумата трябва да е по-голяма от 0 и не повече от 100 000.")]
    [Display(Name = "Сума")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Въведете дата на плащането.")]
    [Display(Name = "Дата на плащане")]
    public DateOnly? PaidOn { get; set; }

    [StringLength(100, ErrorMessage = "Основанието е най-много 100 знака.")]
    [Display(Name = "Основание / номер на документ")]
    public string? Reference { get; set; }
}
