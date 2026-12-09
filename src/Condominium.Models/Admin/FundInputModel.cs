using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class FundInputModel
{
    [Range(1, int.MaxValue)] public int BuildingId { get; set; }

    [Required(ErrorMessage = "Въведете име на фонда.")]
    [StringLength(100, ErrorMessage = "Името е най-много 100 знака.")]
    [Display(Name = "Име на фонда")]
    public string Name { get; set; } = "";
}
