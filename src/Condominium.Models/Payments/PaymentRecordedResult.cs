namespace Condominium.Models;

public record PaymentRecordedResult(int PaymentId, decimal Allocated, decimal Credit, decimal NewBalance);
