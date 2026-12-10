using Condominium.Models;

namespace Condominium.Services.Admin;

public interface ITariffAdminService
{
    Task<List<TariffRow>> ListAsync();
    Task<TariffInputModel> GetAsync(int id);
    Task SaveAsync(TariffInputModel input);
    Task DeleteAsync(int id);
    Task<List<SelectOption>> BuildingOptionsAsync();
    Task<List<SelectOption>> FundOptionsAsync();
}
