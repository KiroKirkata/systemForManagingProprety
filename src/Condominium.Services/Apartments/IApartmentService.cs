using Condominium.Models;

namespace Condominium.Services.Apartments;

public interface IApartmentService
{
    Task<List<ApartmentListItem>> ListAsync(UserAccess access);
    Task<ApartmentDetailsViewModel> DetailsAsync(UserAccess access, int id);
}
