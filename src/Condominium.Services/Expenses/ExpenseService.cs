using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Expenses;

public class ExpenseService(ApplicationDbContext db, IAccessScope scope, TimeProvider clock) : IExpenseService
{
    public async Task<List<ExpenseRow>> ListAsync(UserAccess access)
    {
        var managed = scope.ManagedBuildingIds(access);
        var rows = await db.Expenses.AsNoTracking().Where(e => managed.Contains(e.Fund.BuildingId))
            .OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
            .Select(e => new { e.Id, e.Fund.BuildingId, Building = e.Fund.Building.Name, Fund = e.Fund.Name, e.Date, e.Category,
                e.Description, e.Amount, e.Fund.Building.Currency }).ToListAsync();
        return rows.Select(e => new ExpenseRow(e.Id, e.BuildingId, e.Building, e.Fund, e.Date, e.Category, e.Description,
            e.Amount, e.Currency)).ToList();
    }

    public async Task<List<SelectOption>> FundOptionsAsync(UserAccess access)
    {
        var managed = scope.ManagedBuildingIds(access);
        var rows = await db.Funds.AsNoTracking().Where(f => managed.Contains(f.BuildingId)).OrderBy(f => f.Building.Name).ThenBy(f => f.Name)
            .Select(f => new { f.Id, Building = f.Building.Name, f.Name }).ToListAsync();
        return rows.Select(f => new SelectOption(f.Id, $"{f.Building} — {f.Name}")).ToList();
    }

    public async Task CreateAsync(UserAccess access, ExpenseInputModel input)
    {
        var fund = await db.Funds.SingleOrDefaultAsync(f => f.Id == input.FundId) ?? throw new NotFoundException();
        await scope.EnsureCanManageBuildingAsync(access, fund.BuildingId);
        var date = input.Date ?? throw new BusinessRuleException("Въведете дата.");
        if (date > LocalTime.Today(clock)) throw new BusinessRuleException("Датата на разхода не може да е в бъдещето.");
        var amount = Money.Round(input.Amount);
        if (amount <= 0) throw new BusinessRuleException("Сумата трябва да е по-голяма от 0.");
        db.Expenses.Add(new Expense { FundId = fund.Id, Amount = amount, Date = date, Category = input.Category.Trim(),
            Description = input.Description.Trim() });
        await db.SaveChangesAsync();
    }
}
