using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class LinkRequestInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Изберете апартамент.")]
    [Display(Name = "Апартамент")]
    public int ApartmentId { get; set; }

    [Range(1, 3, ErrorMessage = "Изберете вид на връзката.")]
    [Display(Name = "Качество")]
    public int Kind { get; set; } = 1;
}
