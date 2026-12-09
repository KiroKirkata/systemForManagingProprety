namespace Condominium.Models;

public record FeeRow(int Id, int ApartmentId, string Building, string Apartment, string Tariff, DateOnly Period,
    DateOnly DueDate, decimal Amount, decimal Paid, decimal Outstanding, bool IsOverdue, string Currency);
