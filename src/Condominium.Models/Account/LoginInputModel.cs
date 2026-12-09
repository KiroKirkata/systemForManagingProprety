using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class LoginInputModel
{
    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Въведете парола.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = "";

    [Display(Name = "Запомни ме")]
    public bool RememberMe { get; set; }
}
