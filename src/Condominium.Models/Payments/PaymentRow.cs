namespace Condominium.Models;

public record PaymentRow(int Id, int ApartmentId, string Building, string Apartment, DateTimeOffset PaidAt, decimal Amount,
    decimal Allocated, string Reference, string Currency)
{
    public decimal Unallocated => Amount - Allocated;
}
