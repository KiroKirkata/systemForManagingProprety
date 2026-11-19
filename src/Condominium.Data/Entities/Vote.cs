namespace Condominium.Data;

public class Vote
{
    public int VotingId { get; set; }
    public Voting Voting { get; set; } = null!;
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;
    public int BuildingId { get; set; }
    public string CastById { get; set; } = "";
    public ApplicationUser CastBy { get; set; } = null!;
    public VoteChoice Choice { get; set; }
    public decimal WeightPercent { get; set; }
    public DateTimeOffset CastAt { get; set; }
}
