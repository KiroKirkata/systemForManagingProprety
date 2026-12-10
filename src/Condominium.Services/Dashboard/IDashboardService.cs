using Condominium.Models;

namespace Condominium.Services.Dashboard;

public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(UserAccess access, string displayName);
}
