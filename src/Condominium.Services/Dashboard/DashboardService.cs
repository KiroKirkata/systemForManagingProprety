using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Dashboard;

public class DashboardService(ApplicationDbContext db, IAccessScope scope, IReportService reports, TimeProvider clock) : IDashboardService
{
    public async Task<DashboardViewModel> GetAsync(UserAccess access, string displayName)
    {
        var today = LocalTime.Today(clock);
        var now = clock.GetUtcNow();
        var apartments = await FinanceQueries.ApartmentSummariesAsync(db, scope.VisibleApartments(access), today);
        var ids = apartments.Select(a => a.Id).ToList();
        var buildingIds = apartments.Select(a => a.BuildingId).Distinct().ToList();
        var managed = scope.ManagedBuildingIds(access);
        return new DashboardViewModel
        {
            DisplayName = displayName,
            Apartments = apartments,
            TotalBalance = apartments.Sum(a => a.Balance),
            TotalOverdue = apartments.Sum(a => a.Overdue),
            OpenIssues = await db.Issues.CountAsync(i => ids.Contains(i.ApartmentId) && i.Status != IssueStatus.Resolved),
            ActiveVotings = await db.Votings.CountAsync(v => buildingIds.Contains(v.BuildingId) && !v.IsClosed && v.OpensAt <= now && v.ClosesAt > now),
            UnreadNotifications = await db.Notifications.CountAsync(n => n.UserId == access.UserId && !n.IsRead),
            PendingLinks = await db.Residents.CountAsync(r => !r.IsApproved && managed.Contains(r.Apartment.BuildingId)),
            CashThisYear = access.IsManager || access.IsAdministrator ? await reports.MonthlyCashAsync(managed, today.Year) : []
        };
    }
}
