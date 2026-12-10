namespace Condominium.Services.Payments;

public record OpenFee(int FeeId, DateOnly Period, decimal Outstanding);
public record AvailablePayment(int PaymentId, DateTimeOffset PaidAt, decimal Unallocated);
public record Allocation(int PaymentId, int FeeId, decimal Amount);

// Pure algorithm (no database), so it can be unit tested in isolation.
// Rule: money is applied to the OLDEST unpaid fee first (by period, then id);
// the oldest payment is used first. What cannot be applied stays as credit on the payment.
public static class PaymentAllocator
{
    public static IReadOnlyList<Allocation> Allocate(IEnumerable<AvailablePayment> payments, IEnumerable<OpenFee> fees)
    {
        var result = new List<Allocation>();
        var openFees = fees.Where(f => f.Outstanding > 0).OrderBy(f => f.Period).ThenBy(f => f.FeeId)
            .Select(f => new { f.FeeId, Left = f.Outstanding }).ToList();
        var remaining = openFees.Select(f => f.Left).ToArray();
        var feeIndex = 0;

        foreach (var payment in payments.Where(p => p.Unallocated > 0).OrderBy(p => p.PaidAt).ThenBy(p => p.PaymentId))
        {
            var money = payment.Unallocated;
            while (money > 0 && feeIndex < openFees.Count)
            {
                var amount = Math.Min(money, remaining[feeIndex]);
                result.Add(new Allocation(payment.PaymentId, openFees[feeIndex].FeeId, amount));
                money -= amount;
                remaining[feeIndex] -= amount;
                if (remaining[feeIndex] == 0) feeIndex++;
            }
            if (feeIndex >= openFees.Count) break;
        }
        return result;
    }
}
