using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Reports;

// Cash report of a building: fund balances (all time), monthly income/expenses of a year, debts per apartment.
public class ReportService(ApplicationDbContext db, IAccessScope scope, TimeProvider clock) : IReportService
{
    public async Task<CashReportViewModel?> CashReportAsync(UserAccess access, int? buildingId, int year)
    {
        var buildings = await scope.ManagedBuildingOptionsAsync(access);
        if (buildings.Count == 0) return null;
        var selected = buildingId is null ? buildings[0] : buildings.SingleOrDefault(b => b.Id == buildingId) ?? throw new ForbiddenException();
        var building = await db.Buildings.AsNoTracking().SingleAsync(b => b.Id == selected.Id);

        var funds = await db.Funds.Where(f => f.BuildingId == building.Id).OrderBy(f => f.Name)
            .Select(f => new
            {
                f.Name,
                Income = db.PaymentAllocations.Where(x => x.MonthlyFee.Tariff.FundId == f.Id).Sum(x => (decimal?)x.Amount) ?? 0,
                Expenses = db.Expenses.Where(e => e.FundId == f.Id).Sum(e => (decimal?)e.Amount) ?? 0
            }).ToListAsync();
        var paid = await db.Payments.Where(p => p.Apartment.BuildingId == building.Id).SumAsync(p => (decimal?)p.Amount) ?? 0;
        var allocated = await db.PaymentAllocations.Where(x => x.MonthlyFee.BuildingId == building.Id).SumAsync(x => (decimal?)x.Amount) ?? 0;

        return new CashReportViewModel
        {
            BuildingId = building.Id, Building = building.Name, Currency = building.Currency, Year = year, Buildings = buildings,
            Funds = funds.Select(f => new FundBalanceRow(f.Name, f.Income, f.Expenses, f.Income - f.Expenses)).ToList(),
            UnallocatedCredit = paid - allocated,
            Months = await MonthlyCashAsync(db.Buildings.Where(b => b.Id == building.Id).Select(b => b.Id), year),
            Apartments = await FinanceQueries.ApartmentSummariesAsync(db, db.Apartments.Where(a => a.BuildingId == building.Id),
                LocalTime.Today(clock))
        };
    }

    // Cash basis: income by payment date, expenses by expense date.
    public async Task<List<MonthlyCashRow>> MonthlyCashAsync(IQueryable<int> buildingIds, int year)
    {
        var from = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(-1);
        var to = new DateTimeOffset(year + 1, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(1);
        var payments = await db.Payments.Where(p => buildingIds.Contains(p.Apartment.BuildingId) && p.PaidAt >= from && p.PaidAt < to)
            .Select(p => new { p.PaidAt, p.Amount }).ToListAsync();
        var expenses = await db.Expenses.Where(e => buildingIds.Contains(e.Fund.BuildingId) && e.Date.Year == year)
            .Select(e => new { e.Date, e.Amount }).ToListAsync();
        var income = payments.Select(p => (Date: LocalTime.ToLocal(p.PaidAt), p.Amount)).Where(p => p.Date.Year == year).ToList();
        return Enumerable.Range(1, 12).Select(m => new MonthlyCashRow(m,
            income.Where(p => p.Date.Month == m).Sum(p => p.Amount),
            expenses.Where(e => e.Date.Month == m).Sum(e => e.Amount))).ToList();
    }
}
