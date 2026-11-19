namespace Condominium.Data;

public class PaymentAllocation
{
    public int PaymentId { get; set; }
    public Payment Payment { get; set; } = null!;
    public int MonthlyFeeId { get; set; }
    public MonthlyFee MonthlyFee { get; set; } = null!;
    public int ApartmentId { get; set; }
    public decimal Amount { get; set; }
}
