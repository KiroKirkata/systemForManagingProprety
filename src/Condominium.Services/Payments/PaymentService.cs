using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Events;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Payments;

public class PaymentService(ApplicationDbContext db, IAccessScope scope, IPaymentAllocationService allocation,
    IDomainEventPublisher events, TimeProvider clock) : IPaymentService
{
    // A payment may cover the current debt plus at most this many months in advance.
    public const int MaxMonthsInAdvance = 12;
    public const decimal MaxPrepaymentWithoutFees = 1000m;

    public async Task<PaymentRecordedResult> RecordAsync(UserAccess access, PaymentInputModel input)
    {
        var apartment = await db.Apartments.Where(a => a.Id == input.ApartmentId)
            .Select(a => new { a.Id, a.BuildingId }).SingleOrDefaultAsync() ?? throw new NotFoundException();
        await scope.EnsureCanManageBuildingAsync(access, apartment.BuildingId);

        var amount = Money.Round(input.Amount);
        if (amount <= 0) throw new BusinessRuleException("Сумата трябва да е по-голяма от 0.");
        var paidOn = input.PaidOn ?? throw new BusinessRuleException("Въведете дата на плащането.");
        if (paidOn > LocalTime.Today(clock)) throw new BusinessRuleException("Датата на плащане не може да е в бъдещето.");

        var balance = await BalanceAsync(apartment.Id);
        var monthly = await db.MonthlyFees.Where(f => f.ApartmentId == apartment.Id).GroupBy(f => f.Period)
            .OrderByDescending(g => g.Key).Select(g => g.Sum(f => f.Amount)).FirstOrDefaultAsync();
        var limit = Math.Max(balance, 0) + (monthly > 0 ? monthly * MaxMonthsInAdvance : MaxPrepaymentWithoutFees);
        if (amount > limit)
            throw new BusinessRuleException($"Сумата надвишава допустимото надплащане. Максимум за този апартамент: {limit:F2}.");

        // Unit of Work: the payment and its allocation are saved in one transaction.
        await using var tx = await db.Database.BeginTransactionAsync();
        var payment = new Payment
        {
            ApartmentId = apartment.Id, Amount = amount, RecordedById = access.UserId,
            PaidAt = LocalTime.FromLocal(paidOn.ToDateTime(new TimeOnly(12, 0))),
            Reference = string.IsNullOrWhiteSpace(input.Reference) ? "" : input.Reference.Trim()
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        var allocated = await allocation.AllocateOpenAsync(apartment.Id);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        await events.PublishAsync(new PaymentRecorded(apartment.Id, amount));
        var newBalance = balance - amount;
        return new PaymentRecordedResult(payment.Id, allocated, newBalance < 0 ? -newBalance : 0, newBalance);
    }

    public async Task<List<PaymentRow>> ListAsync(UserAccess access, int? apartmentId = null)
    {
        var ids = scope.VisibleApartments(access).Select(a => a.Id);
        var query = db.Payments.Where(p => ids.Contains(p.ApartmentId));
        if (apartmentId is not null) query = query.Where(p => p.ApartmentId == apartmentId);
        return await FinanceQueries.PaymentRowsAsync(query);
    }

    // Balance = all charges - all payments. Positive = debt, negative = credit.
    public async Task<decimal> BalanceAsync(int apartmentId)
    {
        var charged = await db.MonthlyFees.Where(f => f.ApartmentId == apartmentId).SumAsync(f => (decimal?)f.Amount) ?? 0;
        var paid = await db.Payments.Where(p => p.ApartmentId == apartmentId).SumAsync(p => (decimal?)p.Amount) ?? 0;
        return charged - paid;
    }
}
