using Condominium.Models;

namespace Condominium.Services.Payments;

public interface IPaymentService
{
    Task<PaymentRecordedResult> RecordAsync(UserAccess access, PaymentInputModel input);
    Task<List<PaymentRow>> ListAsync(UserAccess access, int? apartmentId = null);
    Task<decimal> BalanceAsync(int apartmentId);
}
