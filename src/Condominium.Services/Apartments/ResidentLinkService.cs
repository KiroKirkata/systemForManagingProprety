using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Events;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Apartments;

// A user asks to be linked to an apartment; the building manager approves or rejects the link.
public class ResidentLinkService(ApplicationDbContext db, IAccessScope scope, IDomainEventPublisher events) : IResidentLinkService
{
    public async Task<List<SelectOption>> AllApartmentOptionsAsync()
    {
        var rows = await db.Apartments.AsNoTracking().OrderBy(a => a.Building.Name).ThenBy(a => a.Number)
            .Select(a => new { a.Id, Building = a.Building.Name, a.Number }).ToListAsync();
        return rows.Select(a => new SelectOption(a.Id, $"{a.Building} — ап. {a.Number}")).ToList();
    }

    public Task<List<PendingLinkRow>> MyRequestsAsync(UserAccess access)
        => Rows(db.Residents.Where(r => r.UserId == access.UserId && !r.IsApproved));

    public async Task RequestAsync(UserAccess access, LinkRequestInputModel input)
    {
        if (!Enum.IsDefined(typeof(OccupancyKind), input.Kind)) throw new BusinessRuleException("Изберете вид на връзката.");
        if (!await db.Apartments.AnyAsync(a => a.Id == input.ApartmentId)) throw new NotFoundException();
        var existing = await db.Residents.SingleOrDefaultAsync(r => r.ApartmentId == input.ApartmentId && r.UserId == access.UserId);
        if (existing is not null)
            throw new BusinessRuleException(existing.IsApproved ? "Вече сте свързани с този апартамент." : "Заявката вече очаква одобрение.");
        db.Residents.Add(new Resident { ApartmentId = input.ApartmentId, UserId = access.UserId, Kind = (OccupancyKind)input.Kind });
        await db.SaveChangesAsync();
        await events.PublishAsync(new ResidentLinkRequested(input.ApartmentId, access.UserId));
    }

    public Task<List<PendingLinkRow>> PendingAsync(UserAccess access)
    {
        var managed = scope.ManagedBuildingIds(access);
        return Rows(db.Residents.Where(r => !r.IsApproved && managed.Contains(r.Apartment.BuildingId)));
    }

    public async Task DecideAsync(UserAccess access, int apartmentId, string userId, bool approve)
    {
        var link = await db.Residents.Include(r => r.Apartment)
            .SingleOrDefaultAsync(r => r.ApartmentId == apartmentId && r.UserId == userId && !r.IsApproved) ?? throw new NotFoundException();
        await scope.EnsureCanManageBuildingAsync(access, link.Apartment.BuildingId);
        if (approve) link.IsApproved = true;
        else db.Residents.Remove(link);
        await db.SaveChangesAsync();
        await events.PublishAsync(new ResidentLinkDecided(apartmentId, userId, approve));
    }

    private static async Task<List<PendingLinkRow>> Rows(IQueryable<Resident> query)
    {
        var rows = await query.AsNoTracking().OrderBy(r => r.Apartment.Building.Name).ThenBy(r => r.Apartment.Number)
            .Select(r => new { r.ApartmentId, Building = r.Apartment.Building.Name, r.Apartment.Number, r.UserId,
                r.User.DisplayName, r.User.Email, r.Kind }).ToListAsync();
        return rows.Select(r => new PendingLinkRow(r.ApartmentId, r.Building, r.Number, r.UserId, r.DisplayName, r.Email ?? "",
            Labels.Of(r.Kind))).ToList();
    }
}
