namespace Condominium.Data;

// Approved many-to-many membership, distinct from the user's Identity role.
public class Resident
{
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public OccupancyKind Kind { get; set; }
    public bool IsApproved { get; set; }
}
