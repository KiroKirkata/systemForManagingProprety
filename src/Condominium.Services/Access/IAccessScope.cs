using Condominium.Data;
using Condominium.Models;

namespace Condominium.Services;

// Central place for "who may see / manage what". Every service filters through it.
public interface IAccessScope
{
    IQueryable<int> ManagedBuildingIds(UserAccess access);
    IQueryable<Apartment> VisibleApartments(UserAccess access);
    IQueryable<int> VisibleBuildingIds(UserAccess access);
    Task<bool> CanManageBuildingAsync(UserAccess access, int buildingId);
    Task EnsureCanManageBuildingAsync(UserAccess access, int buildingId);
    Task<List<SelectOption>> ManagedBuildingOptionsAsync(UserAccess access);
    Task<List<SelectOption>> ManagedApartmentOptionsAsync(UserAccess access);
    Task<List<SelectOption>> OwnApartmentOptionsAsync(UserAccess access);
}
