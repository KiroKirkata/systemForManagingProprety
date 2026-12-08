using System.ComponentModel.DataAnnotations;

namespace Condominium.Data;

public class Payment
{
    public int Id { get; set; }
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTimeOffset PaidAt { get; set; }
    [MaxLength(100)] public string Reference { get; set; } = "";
    public string? RecordedById { get; set; }
    public ICollection<PaymentAllocation> Allocations { get; set; } = new List<PaymentAllocation>();
}
