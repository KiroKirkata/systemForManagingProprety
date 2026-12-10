using Condominium.Models;

namespace Condominium.Services.Admin;

public interface IBuildingAdminService
{
    Task<List<BuildingRow>> ListAsync();
    Task<BuildingDetailsViewModel> DetailsAsync(int id);
    Task<BuildingInputModel> GetAsync(int id);
    Task<int> SaveAsync(BuildingInputModel input);
    Task DeleteAsync(int id);
    Task<ApartmentInputModel> GetApartmentAsync(int id);
    Task SaveApartmentAsync(ApartmentInputModel input);
    Task<int> DeleteApartmentAsync(int id);
    Task AddFundAsync(FundInputModel input);
    Task<int> DeleteFundAsync(int id);
}
