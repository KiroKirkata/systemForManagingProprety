namespace Condominium.Models;

public class ApartmentDetailsViewModel
{
    public required ApartmentListItem Summary { get; init; }
    public IReadOnlyList<FeeRow> Fees { get; init; } = [];
    public IReadOnlyList<PaymentRow> Payments { get; init; } = [];
    public IReadOnlyList<ResidentRow> Residents { get; init; } = [];
    public bool CanManage { get; init; }
}
