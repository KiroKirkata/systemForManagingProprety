using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services;

public class AccessScope(ApplicationDbContext db) : IAccessScope
{
    public IQueryable<int> ManagedBuildingIds(UserAccess access)
    {
        if (access.IsAdministrator) return db.Buildings.Select(b => b.Id);
        if (access.IsManager) return db.BuildingManagers.Where(m => m.UserId == access.UserId).Select(m => m.BuildingId);
        return db.Buildings.Where(b => false).Select(b => b.Id);
    }

    // Administrators see everything, managers their buildings, residents only approved apartments.
    public IQueryable<Apartment> VisibleApartments(UserAccess access)
    {
        var managed = ManagedBuildingIds(access);
        return db.Apartments.AsNoTracking().Where(a => managed.Contains(a.BuildingId)
            || a.Residents.Any(r => r.UserId == access.UserId && r.IsApproved));
    }

    public IQueryable<int> VisibleBuildingIds(UserAccess access)
        => VisibleApartments(access).Select(a => a.BuildingId).Distinct();

    public Task<bool> CanManageBuildingAsync(UserAccess access, int buildingId)
        => ManagedBuildingIds(access).AnyAsync(id => id == buildingId);

    public async Task EnsureCanManageBuildingAsync(UserAccess access, int buildingId)
    {
        if (!await CanManageBuildingAsync(access, buildingId)) throw new ForbiddenException();
    }

    public async Task<List<SelectOption>> ManagedBuildingOptionsAsync(UserAccess access)
    {
        var ids = ManagedBuildingIds(access);
        return await db.Buildings.AsNoTracking().Where(b => ids.Contains(b.Id)).OrderBy(b => b.Name)
            .Select(b => new SelectOption(b.Id, b.Name)).ToListAsync();
    }

    public async Task<List<SelectOption>> ManagedApartmentOptionsAsync(UserAccess access)
    {
        var ids = ManagedBuildingIds(access);
        var rows = await db.Apartments.AsNoTracking().Where(a => ids.Contains(a.BuildingId))
            .OrderBy(a => a.Building.Name).ThenBy(a => a.Number)
            .Select(a => new { a.Id, Building = a.Building.Name, a.Number }).ToListAsync();
        return rows.Select(a => new SelectOption(a.Id, $"{a.Building} — ап. {a.Number}")).ToList();
    }

    public async Task<List<SelectOption>> OwnApartmentOptionsAsync(UserAccess access)
    {
        var rows = await db.Residents.AsNoTracking().Where(r => r.UserId == access.UserId && r.IsApproved)
            .OrderBy(r => r.Apartment.Building.Name).ThenBy(r => r.Apartment.Number)
            .Select(r => new { r.ApartmentId, Building = r.Apartment.Building.Name, r.Apartment.Number }).ToListAsync();
        return rows.Select(a => new SelectOption(a.ApartmentId, $"{a.Building} — ап. {a.Number}")).ToList();
    }
}
