using Condominium.Models;

namespace Condominium.Services.Reports;

public interface IReportService
{
    Task<CashReportViewModel?> CashReportAsync(UserAccess access, int? buildingId, int year);
    Task<List<MonthlyCashRow>> MonthlyCashAsync(IQueryable<int> buildingIds, int year);
}
