using Condominium.Models;

namespace Condominium.Services.Issues;

public interface IIssueService
{
    Task<List<IssueRow>> ListAsync(UserAccess access);
    Task<IssueDetailsViewModel> DetailsAsync(UserAccess access, int id);
    Task<int> CreateAsync(UserAccess access, IssueInputModel input);
    Task ChangeStatusAsync(UserAccess access, int id, int newStatus);
}
