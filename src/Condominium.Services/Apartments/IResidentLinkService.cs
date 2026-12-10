using Condominium.Models;

namespace Condominium.Services.Apartments;

public interface IResidentLinkService
{
    Task<List<SelectOption>> AllApartmentOptionsAsync();
    Task<List<PendingLinkRow>> MyRequestsAsync(UserAccess access);
    Task RequestAsync(UserAccess access, LinkRequestInputModel input);
    Task<List<PendingLinkRow>> PendingAsync(UserAccess access);
    Task DecideAsync(UserAccess access, int apartmentId, string userId, bool approve);
}
