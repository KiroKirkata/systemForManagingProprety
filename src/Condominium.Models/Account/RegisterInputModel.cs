using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class RegisterInputModel
{
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 150 знака.")]
    [Display(Name = "Име и фамилия")]
    public string DisplayName { get; set; } = "";

    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Въведете парола.")]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Паролата трябва да е поне 12 знака.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Потвърдете паролата.")]
    [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    [DataType(DataType.Password)]
    [Display(Name = "Потвърждение на паролата")]
    public string ConfirmPassword { get; set; } = "";
}
