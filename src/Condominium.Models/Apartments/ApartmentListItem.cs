namespace Condominium.Models;

// Balance = Charged - Paid. Positive means debt, negative means credit (overpayment).
public record ApartmentListItem(int Id, int BuildingId, string Building, string Number, int Floor, int ResidentCount,
    decimal IdealSharePercent, decimal Charged, decimal Paid, decimal Balance, decimal Overdue, string Currency);
