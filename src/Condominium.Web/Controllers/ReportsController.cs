using Condominium.Models;
using Condominium.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Controllers;

[Authorize(Roles = ManagerRoles)]
public class ReportsController(IReportService reports, TimeProvider clock) : AppController
{
    public Task<IActionResult> Index(int? buildingId, int? year) => Query(async () =>
    {
        var y = year is >= 2000 and <= 2100 ? year.Value : LocalTime.Today(clock).Year;
        return View(await reports.CashReportAsync(Access, buildingId, y));
    });
}
