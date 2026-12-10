using Condominium.Models;

namespace Condominium.Services.Fees;

public interface IBillingService
{
    Task<GenerateFeesResult> GenerateAsync(UserAccess access, int buildingId, DateOnly period, int dueDay);
    Task<List<FeeRow>> ListAsync(UserAccess access, bool onlyUnpaid);
}
