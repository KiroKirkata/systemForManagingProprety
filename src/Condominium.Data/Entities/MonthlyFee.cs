namespace Condominium.Data;

public class MonthlyFee
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;
    public int TariffId { get; set; }
    public Tariff Tariff { get; set; } = null!;
    // Always first day of month; one charge per apartment and month in this initial model.
    public DateOnly Period { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal Amount { get; set; }
}
