namespace Condominium.Models;

public record PaymentViewModel(string Building, string Apartment, DateTimeOffset PaidAt, decimal Amount, string Currency, string Reference);
