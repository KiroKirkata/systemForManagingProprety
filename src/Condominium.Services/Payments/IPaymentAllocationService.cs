namespace Condominium.Services.Payments;

public interface IPaymentAllocationService
{
    // Applies all unallocated payment money of the apartment to its open fees. Caller saves and owns the transaction.
    Task<decimal> AllocateOpenAsync(int apartmentId);
}
