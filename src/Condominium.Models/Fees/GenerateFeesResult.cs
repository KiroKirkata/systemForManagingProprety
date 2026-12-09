namespace Condominium.Models;

public record GenerateFeesResult(int Created, int AlreadyExisting, int SkippedZero, DateOnly Period);
