using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Admin;

public class TariffAdminService(ApplicationDbContext db) : ITariffAdminService
{
    public async Task<List<TariffRow>> ListAsync()
    {
        var rows = await db.Tariffs.AsNoTracking().OrderBy(t => t.BuildingId).ThenBy(t => t.EffectiveFrom)
            .Select(t => new { t.Id, t.BuildingId, Building = t.Fund.Building.Name, Fund = t.Fund.Name, t.Name, t.Method, t.Rate,
                t.EffectiveFrom, t.EffectiveTo, t.Fund.Building.Currency }).ToListAsync();
        return rows.Select(t => new TariffRow(t.Id, t.BuildingId, t.Building, t.Fund, t.Name, Labels.Of(t.Method), t.Rate,
            t.EffectiveFrom, t.EffectiveTo, t.Currency)).ToList();
    }

    public async Task<TariffInputModel> GetAsync(int id)
        => await db.Tariffs.AsNoTracking().Where(t => t.Id == id).Select(t => new TariffInputModel
        {
            Id = t.Id, BuildingId = t.BuildingId, FundId = t.FundId, Name = t.Name, Method = (int)t.Method, Rate = t.Rate,
            EffectiveFrom = t.EffectiveFrom, EffectiveTo = t.EffectiveTo
        }).SingleOrDefaultAsync() ?? throw new NotFoundException();

    public async Task SaveAsync(TariffInputModel input)
    {
        if (!Enum.IsDefined(typeof(TariffMethod), input.Method)) throw new BusinessRuleException("Изберете начин на изчисление.");
        var from = input.EffectiveFrom ?? throw new BusinessRuleException("Въведете начална дата.");
        if (input.EffectiveTo is not null && input.EffectiveTo < from)
            throw new BusinessRuleException("Крайната дата трябва да е след началната.");
        if (!await db.Funds.AnyAsync(f => f.Id == input.FundId && f.BuildingId == input.BuildingId))
            throw new BusinessRuleException("Избраният фонд не принадлежи на избраната сграда.");

        var tariff = input.Id == 0 ? new Tariff() : await db.Tariffs.FindAsync(input.Id) ?? throw new NotFoundException();
        if (input.Id != 0 && tariff.BuildingId != input.BuildingId && await db.MonthlyFees.AnyAsync(f => f.TariffId == tariff.Id))
            throw new BusinessRuleException("Тарифата има начисления и не може да бъде преместена в друга сграда.");
        tariff.BuildingId = input.BuildingId;
        tariff.FundId = input.FundId;
        tariff.Name = input.Name.Trim();
        tariff.Method = (TariffMethod)input.Method;
        tariff.Rate = Money.Round(input.Rate);
        tariff.EffectiveFrom = from;
        tariff.EffectiveTo = input.EffectiveTo;
        if (input.Id == 0) db.Tariffs.Add(tariff);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tariff = await db.Tariffs.FindAsync(id) ?? throw new NotFoundException();
        if (await db.MonthlyFees.AnyAsync(f => f.TariffId == id))
            throw new BusinessRuleException("Тарифата е използвана в начисления. Задайте крайна дата вместо да я изтривате.");
        db.Tariffs.Remove(tariff);
        await db.SaveChangesAsync();
    }

    public Task<List<SelectOption>> BuildingOptionsAsync()
        => db.Buildings.AsNoTracking().OrderBy(b => b.Name).Select(b => new SelectOption(b.Id, b.Name)).ToListAsync();

    public async Task<List<SelectOption>> FundOptionsAsync()
    {
        var rows = await db.Funds.AsNoTracking().OrderBy(f => f.Building.Name).ThenBy(f => f.Name)
            .Select(f => new { f.Id, Building = f.Building.Name, f.Name }).ToListAsync();
        return rows.Select(f => new SelectOption(f.Id, $"{f.Building} — {f.Name}")).ToList();
    }
}
