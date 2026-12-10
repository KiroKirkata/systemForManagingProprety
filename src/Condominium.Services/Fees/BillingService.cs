using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Events;
using Condominium.Services.Payments;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Fees;

public class BillingService(ApplicationDbContext db, IAccessScope scope, FeeCalculator calculator,
    IPaymentAllocationService allocation, IDomainEventPublisher events, TimeProvider clock) : IBillingService
{
    public async Task<GenerateFeesResult> GenerateAsync(UserAccess access, int buildingId, DateOnly period, int dueDay)
    {
        await scope.EnsureCanManageBuildingAsync(access, buildingId);
        if (dueDay is < 1 or > 28) throw new BusinessRuleException("Денят на падежа трябва да е между 1 и 28.");
        period = new DateOnly(period.Year, period.Month, 1);
        var lastDay = period.AddMonths(1).AddDays(-1);

        // A tariff applies to the month if its validity period overlaps the month.
        var tariffs = await db.Tariffs.Where(t => t.BuildingId == buildingId && t.EffectiveFrom <= lastDay
            && (t.EffectiveTo == null || t.EffectiveTo >= period)).ToListAsync();
        if (tariffs.Count == 0) throw new BusinessRuleException($"Няма активна тарифа за {period:MM.yyyy}.");
        var apartments = await db.Apartments.Where(a => a.BuildingId == buildingId).ToListAsync();
        if (apartments.Count == 0) throw new BusinessRuleException("Сградата няма апартаменти.");

        // Service-level check; the unique index (ApartmentId, TariffId, Period) is the final guarantee.
        var existing = (await db.MonthlyFees.Where(f => f.BuildingId == buildingId && f.Period == period)
            .Select(f => new { f.ApartmentId, f.TariffId }).ToListAsync())
            .Select(x => (x.ApartmentId, x.TariffId)).ToHashSet();

        int created = 0, already = 0, zero = 0;
        var dueDate = period.AddDays(dueDay - 1);
        await using var tx = await db.Database.BeginTransactionAsync();
        foreach (var apartment in apartments)
            foreach (var tariff in tariffs)
            {
                if (existing.Contains((apartment.Id, tariff.Id))) { already++; continue; }
                var amount = calculator.Calculate(apartment, tariff);
                if (amount <= 0) { zero++; continue; }
                db.MonthlyFees.Add(new MonthlyFee { BuildingId = buildingId, ApartmentId = apartment.Id, TariffId = tariff.Id,
                    Period = period, DueDate = dueDate, Amount = amount });
                created++;
            }

        if (created == 0)
            throw new BusinessRuleException(already > 0
                ? $"Таксите за {period:MM.yyyy} вече са начислени. Повторно начисляване не е възможно."
                : "Няма суми за начисляване (всички изчислени суми са 0).");
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new BusinessRuleException($"Таксите за {period:MM.yyyy} вече са начислени. Повторно начисляване не е възможно.");
        }

        // Existing credit (overpayments) is applied to the new charges immediately.
        foreach (var apartment in apartments) await allocation.AllocateOpenAsync(apartment.Id);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        await events.PublishAsync(new FeesGenerated(buildingId, period, created));
        return new GenerateFeesResult(created, already, zero, period);
    }

    public async Task<List<FeeRow>> ListAsync(UserAccess access, bool onlyUnpaid)
    {
        var ids = scope.VisibleApartments(access).Select(a => a.Id);
        return await FinanceQueries.FeeRowsAsync(db, db.MonthlyFees.Where(f => ids.Contains(f.ApartmentId)),
            LocalTime.Today(clock), onlyUnpaid);
    }
}
