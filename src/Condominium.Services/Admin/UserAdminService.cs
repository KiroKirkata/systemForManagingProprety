using Condominium.Data;
using Condominium.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Admin;

// Roles and building-manager assignments of users.
public class UserAdminService(ApplicationDbContext db, UserManager<ApplicationUser> users) : IUserAdminService
{
    public async Task<List<UserRow>> ListAsync()
    {
        var list = await db.Users.AsNoTracking().OrderBy(u => u.Email).Select(u => new { u.Id, u.Email, u.DisplayName }).ToListAsync();
        var roles = await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id select new { ur.UserId, r.Name }).ToListAsync();
        var managed = await db.BuildingManagers.AsNoTracking().Select(m => new { m.UserId, m.Building.Name }).ToListAsync();
        return list.Select(u => new UserRow(u.Id, u.Email ?? "", u.DisplayName,
            roles.Where(r => r.UserId == u.Id).Select(r => RoleText(r.Name)).ToList(),
            string.Join(", ", managed.Where(m => m.UserId == u.Id).Select(m => m.Name)))).ToList();
    }

    public async Task<UserEditModel> GetAsync(string id)
    {
        var user = await users.FindByIdAsync(id) ?? throw new NotFoundException();
        var userRoles = await users.GetRolesAsync(user);
        return new UserEditModel
        {
            Id = user.Id, Email = user.Email ?? "", DisplayName = user.DisplayName,
            IsResident = userRoles.Contains(Roles.Resident), IsManager = userRoles.Contains(Roles.Manager),
            IsAdministrator = userRoles.Contains(Roles.Administrator),
            ManagedBuildingIds = await db.BuildingManagers.Where(m => m.UserId == id).Select(m => m.BuildingId).ToListAsync(),
            Buildings = await db.Buildings.OrderBy(b => b.Name).Select(b => new SelectOption(b.Id, b.Name)).ToListAsync()
        };
    }

    public async Task SaveAsync(string currentUserId, UserEditModel model)
    {
        var user = await users.FindByIdAsync(model.Id) ?? throw new NotFoundException();
        if (user.Id == currentUserId && !model.IsAdministrator)
            throw new BusinessRuleException("Не можете да премахнете собствената си администраторска роля.");
        if (!model.IsResident && !model.IsManager && !model.IsAdministrator)
            throw new BusinessRuleException("Потребителят трябва да има поне една роля.");

        await SetRole(user, Roles.Resident, model.IsResident);
        await SetRole(user, Roles.Manager, model.IsManager);
        await SetRole(user, Roles.Administrator, model.IsAdministrator);

        var wanted = model.IsManager ? model.ManagedBuildingIds.Distinct().ToList() : [];
        var validIds = await db.Buildings.Where(b => wanted.Contains(b.Id)).Select(b => b.Id).ToListAsync();
        var current = await db.BuildingManagers.Where(m => m.UserId == user.Id).ToListAsync();
        db.BuildingManagers.RemoveRange(current.Where(m => !validIds.Contains(m.BuildingId)));
        foreach (var id in validIds.Where(id => current.All(m => m.BuildingId != id)))
            db.BuildingManagers.Add(new BuildingManager { BuildingId = id, UserId = user.Id });
        await db.SaveChangesAsync();
    }

    private async Task SetRole(ApplicationUser user, string role, bool wanted)
    {
        var has = await users.IsInRoleAsync(user, role);
        IdentityResult? result = wanted && !has ? await users.AddToRoleAsync(user, role)
            : !wanted && has ? await users.RemoveFromRoleAsync(user, role) : null;
        if (result is { Succeeded: false }) throw new BusinessRuleException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    public static string RoleText(string? role) => role switch
    {
        Roles.Resident => "Живущ",
        Roles.Manager => "Домоуправител",
        Roles.Administrator => "Администратор",
        _ => role ?? ""
    };
}
