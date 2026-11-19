namespace Condominium.Models;

public record FeeViewModel(string Building, string Apartment, DateOnly Period, DateOnly DueDate, decimal Amount, string Currency);
