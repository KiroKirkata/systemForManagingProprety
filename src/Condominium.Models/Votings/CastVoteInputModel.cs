using System.ComponentModel.DataAnnotations;

namespace Condominium.Models;

public class CastVoteInputModel
{
    [Range(1, int.MaxValue)] public int VotingId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Изберете апартамент.")] public int ApartmentId { get; set; }
    [Range(1, 3, ErrorMessage = "Изберете \"за\", \"против\" или \"въздържал се\".")] public int Choice { get; set; }
}
