using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services;

// Shared read queries for financial overviews (used by several services).
public static class FinanceQueries
{
    public static async Task<List<ApartmentListItem>> ApartmentSummariesAsync(ApplicationDbContext db, IQueryable<Apartment> apartments, DateOnly today)
    {
        var rows = await apartments.OrderBy(a => a.Building.Name).ThenBy(a => a.Floor).ThenBy(a => a.Number)
            .Select(a => new
            {
                a.Id, a.BuildingId, Building = a.Building.Name, a.Number, a.Floor, a.ResidentCount, a.IdealSharePercent,
                Currency = a.Building.Currency,
                Charged = db.MonthlyFees.Where(f => f.ApartmentId == a.Id).Sum(f => (decimal?)f.Amount) ?? 0,
                Paid = db.Payments.Where(p => p.ApartmentId == a.Id).Sum(p => (decimal?)p.Amount) ?? 0,
                OverdueCharged = db.MonthlyFees.Where(f => f.ApartmentId == a.Id && f.DueDate < today).Sum(f => (decimal?)f.Amount) ?? 0,
                OverdueCovered = db.PaymentAllocations.Where(x => x.ApartmentId == a.Id && x.MonthlyFee.DueDate < today).Sum(x => (decimal?)x.Amount) ?? 0
            }).ToListAsync();
        return rows.Select(a => new ApartmentListItem(a.Id, a.BuildingId, a.Building, a.Number, a.Floor, a.ResidentCount,
            a.IdealSharePercent, a.Charged, a.Paid, a.Charged - a.Paid, a.OverdueCharged - a.OverdueCovered, a.Currency)).ToList();
    }

    public static async Task<List<FeeRow>> FeeRowsAsync(ApplicationDbContext db, IQueryable<MonthlyFee> fees, DateOnly today, bool onlyUnpaid)
    {
        var rows = await fees.OrderByDescending(f => f.Period).ThenBy(f => f.Apartment.Building.Name).ThenBy(f => f.Apartment.Number)
            .Select(f => new
            {
                f.Id, f.ApartmentId, Building = f.Apartment.Building.Name, Apartment = f.Apartment.Number, Tariff = f.Tariff.Name,
                f.Period, f.DueDate, f.Amount, Currency = f.Apartment.Building.Currency,
                Paid = f.Allocations.Sum(x => (decimal?)x.Amount) ?? 0
            }).ToListAsync();
        return rows.Select(f => new FeeRow(f.Id, f.ApartmentId, f.Building, f.Apartment, f.Tariff, f.Period, f.DueDate, f.Amount,
                f.Paid, f.Amount - f.Paid, f.Amount - f.Paid > 0 && f.DueDate < today, f.Currency))
            .Where(f => !onlyUnpaid || f.Outstanding > 0).ToList();
    }

    public static async Task<List<PaymentRow>> PaymentRowsAsync(IQueryable<Payment> payments)
    {
        var rows = await payments.OrderByDescending(p => p.PaidAt).ThenByDescending(p => p.Id)
            .Select(p => new
            {
                p.Id, p.ApartmentId, Building = p.Apartment.Building.Name, Apartment = p.Apartment.Number, p.PaidAt, p.Amount,
                Allocated = p.Allocations.Sum(x => (decimal?)x.Amount) ?? 0, p.Reference, Currency = p.Apartment.Building.Currency
            }).ToListAsync();
        return rows.Select(p => new PaymentRow(p.Id, p.ApartmentId, p.Building, p.Apartment, p.PaidAt, p.Amount, p.Allocated,
            p.Reference, p.Currency)).ToList();
    }

    // Income of a fund = money allocated to fees whose tariff belongs to the fund.
    public static async Task<List<FundRow>> FundBalancesAsync(ApplicationDbContext db, int buildingId)
    {
        var rows = await db.Funds.Where(f => f.BuildingId == buildingId).OrderBy(f => f.Name)
            .Select(f => new
            {
                f.Id, f.Name,
                Income = db.PaymentAllocations.Where(x => x.MonthlyFee.Tariff.FundId == f.Id).Sum(x => (decimal?)x.Amount) ?? 0,
                Expenses = db.Expenses.Where(e => e.FundId == f.Id).Sum(e => (decimal?)e.Amount) ?? 0
            }).ToListAsync();
        return rows.Select(r => new FundRow(r.Id, r.Name, r.Income - r.Expenses)).ToList();
    }
}
