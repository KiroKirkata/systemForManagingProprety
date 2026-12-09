using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class VotingInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете сграда.")]
    [Display(Name = "Сграда")]
    public int BuildingId { get; set; }

    [Required(ErrorMessage = "Въведете тема.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Темата трябва да е между 3 и 200 знака.")]
    [Display(Name = "Тема")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Опишете правилото за решение.")]
    [StringLength(1000, ErrorMessage = "Описанието е най-много 1000 знака.")]
    [Display(Name = "Правило / описание")]
    public string RuleDescription { get; set; } = "";

    [Required(ErrorMessage = "Въведете начало.")]
    [Display(Name = "Начало")]
    public DateTime? OpensAt { get; set; }

    [Required(ErrorMessage = "Въведете срок.")]
    [Display(Name = "Срок")]
    public DateTime? ClosesAt { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessage = "Кворумът трябва да е между 0 и 100%.")]
    [Display(Name = "Кворум, %")]
    public decimal QuorumPercent { get; set; } = 67m;

    [Range(typeof(decimal), "0", "99.99", ErrorMessage = "Мнозинството трябва да е между 0 и 99.99%.")]
    [Display(Name = "Мнозинство, % (повече от)")]
    public decimal MajorityPercent { get; set; } = 50m;

    [Range(1, 2, ErrorMessage = "Изберете тежест на гласа.")]
    [Display(Name = "Тежест на гласа")]
    public int WeightMethod { get; set; } = 1;
}
