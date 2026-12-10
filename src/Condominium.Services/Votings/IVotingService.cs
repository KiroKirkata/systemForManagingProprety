using Condominium.Models;

namespace Condominium.Services.Votings;

public interface IVotingService
{
    Task<List<VotingRow>> ListAsync(UserAccess access);
    Task<VotingDetailsViewModel> DetailsAsync(UserAccess access, int id);
    Task<int> CreateAsync(UserAccess access, VotingInputModel input);
    Task CastAsync(UserAccess access, CastVoteInputModel input);
    Task<int> CloseExpiredAsync();
}
