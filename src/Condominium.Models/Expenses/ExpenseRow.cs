namespace Condominium.Models;

public record ExpenseRow(int Id, int BuildingId, string Building, string Fund, DateOnly Date, string Category,
    string Description, decimal Amount, string Currency);
