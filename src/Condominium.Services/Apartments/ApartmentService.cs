using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Payments;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Apartments;

public class ApartmentService(ApplicationDbContext db, IAccessScope scope, IPaymentService payments, TimeProvider clock) : IApartmentService
{
    public Task<List<ApartmentListItem>> ListAsync(UserAccess access)
        => FinanceQueries.ApartmentSummariesAsync(db, scope.VisibleApartments(access), LocalTime.Today(clock));

    public async Task<ApartmentDetailsViewModel> DetailsAsync(UserAccess access, int id)
    {
        var today = LocalTime.Today(clock);
        var summary = (await FinanceQueries.ApartmentSummariesAsync(db, scope.VisibleApartments(access).Where(a => a.Id == id), today))
            .SingleOrDefault() ?? throw new NotFoundException();
        var canManage = await scope.CanManageBuildingAsync(access, summary.BuildingId);
        var residents = await db.Residents.AsNoTracking().Where(r => r.ApartmentId == id && (canManage || r.UserId == access.UserId))
            .Select(r => new { r.UserId, r.User.DisplayName, r.User.Email, r.Kind, r.IsApproved }).ToListAsync();
        return new ApartmentDetailsViewModel
        {
            Summary = summary,
            CanManage = canManage,
            Fees = await FinanceQueries.FeeRowsAsync(db, db.MonthlyFees.Where(f => f.ApartmentId == id), today, onlyUnpaid: false),
            Payments = await payments.ListAsync(access, id),
            Residents = residents.Select(r => new ResidentRow(r.UserId, r.DisplayName, r.Email ?? "", Labels.Of(r.Kind), r.IsApproved)).ToList()
        };
    }
}
