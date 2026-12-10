using Condominium.Data;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Payments;

public class PaymentAllocationService(ApplicationDbContext db) : IPaymentAllocationService
{
    public async Task<decimal> AllocateOpenAsync(int apartmentId)
    {
        var fees = await db.MonthlyFees.Where(f => f.ApartmentId == apartmentId)
            .Select(f => new OpenFee(f.Id, f.Period, f.Amount - (f.Allocations.Sum(x => (decimal?)x.Amount) ?? 0))).ToListAsync();
        var payments = await db.Payments.Where(p => p.ApartmentId == apartmentId)
            .Select(p => new AvailablePayment(p.Id, p.PaidAt, p.Amount - (p.Allocations.Sum(x => (decimal?)x.Amount) ?? 0))).ToListAsync();
        var allocations = PaymentAllocator.Allocate(payments, fees);
        if (allocations.Count == 0) return 0;

        var existing = await db.PaymentAllocations.Where(x => x.ApartmentId == apartmentId)
            .ToDictionaryAsync(x => (x.PaymentId, x.MonthlyFeeId));
        foreach (var a in allocations)
        {
            if (existing.TryGetValue((a.PaymentId, a.FeeId), out var row)) row.Amount += a.Amount;
            else db.PaymentAllocations.Add(new PaymentAllocation
                { ApartmentId = apartmentId, PaymentId = a.PaymentId, MonthlyFeeId = a.FeeId, Amount = a.Amount });
        }
        return allocations.Sum(a => a.Amount);
    }
}
