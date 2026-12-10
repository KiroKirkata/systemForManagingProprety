using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Admin;

// CRUD for buildings, apartments and funds (administrator only; enforced in the Admin area controllers).
public class BuildingAdminService(ApplicationDbContext db, TimeProvider clock) : IBuildingAdminService
{
    public async Task<List<BuildingRow>> ListAsync()
    {
        var rows = await db.Buildings.AsNoTracking().OrderBy(b => b.Name)
            .Select(b => new { b.Id, b.Name, b.Address, b.Currency,
                Apartments = db.Apartments.Count(a => a.BuildingId == b.Id), Funds = db.Funds.Count(f => f.BuildingId == b.Id) }).ToListAsync();
        var managers = await db.BuildingManagers.AsNoTracking().Select(m => new { m.BuildingId, m.User.DisplayName }).ToListAsync();
        return rows.Select(b => new BuildingRow(b.Id, b.Name, b.Address, b.Currency, b.Apartments, b.Funds,
            string.Join(", ", managers.Where(m => m.BuildingId == b.Id).Select(m => m.DisplayName)))).ToList();
    }

    public async Task<BuildingDetailsViewModel> DetailsAsync(int id)
    {
        var row = (await ListAsync()).SingleOrDefault(b => b.Id == id) ?? throw new NotFoundException();
        var apartments = await FinanceQueries.ApartmentSummariesAsync(db, db.Apartments.Where(a => a.BuildingId == id), LocalTime.Today(clock));
        return new BuildingDetailsViewModel
        {
            Building = row, Apartments = apartments, Funds = await FinanceQueries.FundBalancesAsync(db, id),
            IdealShareTotal = apartments.Sum(a => a.IdealSharePercent)
        };
    }

    public async Task<BuildingInputModel> GetAsync(int id)
        => await db.Buildings.AsNoTracking().Where(b => b.Id == id)
            .Select(b => new BuildingInputModel { Id = b.Id, Name = b.Name, Address = b.Address, Currency = b.Currency })
            .SingleOrDefaultAsync() ?? throw new NotFoundException();

    public async Task<int> SaveAsync(BuildingInputModel input)
    {
        var building = input.Id == 0 ? new Building() : await db.Buildings.FindAsync(input.Id) ?? throw new NotFoundException();
        building.Name = input.Name.Trim();
        building.Address = input.Address.Trim();
        building.Currency = input.Currency.Trim().ToUpperInvariant();
        if (input.Id == 0) db.Buildings.Add(building);
        await db.SaveChangesAsync();
        return building.Id;
    }

    public async Task DeleteAsync(int id)
    {
        var building = await db.Buildings.FindAsync(id) ?? throw new NotFoundException();
        if (await db.Apartments.AnyAsync(a => a.BuildingId == id) || await db.Funds.AnyAsync(f => f.BuildingId == id)
            || await db.Votings.AnyAsync(v => v.BuildingId == id))
            throw new BusinessRuleException("Сградата има апартаменти, фондове или гласувания и не може да бъде изтрита.");
        db.BuildingManagers.RemoveRange(db.BuildingManagers.Where(m => m.BuildingId == id));
        db.Buildings.Remove(building);
        await db.SaveChangesAsync();
    }

    public async Task<ApartmentInputModel> GetApartmentAsync(int id)
        => await db.Apartments.AsNoTracking().Where(a => a.Id == id)
            .Select(a => new ApartmentInputModel { Id = a.Id, BuildingId = a.BuildingId, Number = a.Number, Floor = a.Floor,
                ResidentCount = a.ResidentCount, IdealSharePercent = a.IdealSharePercent })
            .SingleOrDefaultAsync() ?? throw new NotFoundException();

    public async Task SaveApartmentAsync(ApartmentInputModel input)
    {
        if (!await db.Buildings.AnyAsync(b => b.Id == input.BuildingId)) throw new NotFoundException();
        var number = input.Number.Trim();
        if (await db.Apartments.AnyAsync(a => a.BuildingId == input.BuildingId && a.Number == number && a.Id != input.Id))
            throw new BusinessRuleException($"Апартамент с номер {number} вече съществува в сградата.");
        var otherShares = await db.Apartments.Where(a => a.BuildingId == input.BuildingId && a.Id != input.Id)
            .SumAsync(a => (decimal?)a.IdealSharePercent) ?? 0;
        if (otherShares + input.IdealSharePercent > 100m)
            throw new BusinessRuleException($"Сборът на идеалните части ще стане {otherShares + input.IdealSharePercent:0.######}% и надвишава 100%.");

        var apartment = input.Id == 0 ? new Apartment { BuildingId = input.BuildingId }
            : await db.Apartments.SingleOrDefaultAsync(a => a.Id == input.Id && a.BuildingId == input.BuildingId) ?? throw new NotFoundException();
        apartment.Number = number;
        apartment.Floor = input.Floor;
        apartment.ResidentCount = input.ResidentCount;
        apartment.IdealSharePercent = input.IdealSharePercent;
        if (input.Id == 0) db.Apartments.Add(apartment);
        await db.SaveChangesAsync();
    }

    public async Task<int> DeleteApartmentAsync(int id)
    {
        var apartment = await db.Apartments.FindAsync(id) ?? throw new NotFoundException();
        if (await db.MonthlyFees.AnyAsync(f => f.ApartmentId == id) || await db.Payments.AnyAsync(p => p.ApartmentId == id)
            || await db.Issues.AnyAsync(i => i.ApartmentId == id) || await db.Votes.AnyAsync(v => v.ApartmentId == id)
            || await db.Residents.AnyAsync(r => r.ApartmentId == id))
            throw new BusinessRuleException("Апартаментът има история (такси, плащания, живущи, сигнали или гласове) и не може да бъде изтрит.");
        db.Apartments.Remove(apartment);
        await db.SaveChangesAsync();
        return apartment.BuildingId;
    }

    public async Task AddFundAsync(FundInputModel input)
    {
        if (!await db.Buildings.AnyAsync(b => b.Id == input.BuildingId)) throw new NotFoundException();
        var name = input.Name.Trim();
        if (await db.Funds.AnyAsync(f => f.BuildingId == input.BuildingId && f.Name == name))
            throw new BusinessRuleException("Фонд с това име вече съществува.");
        db.Funds.Add(new Fund { BuildingId = input.BuildingId, Name = name });
        await db.SaveChangesAsync();
    }

    public async Task<int> DeleteFundAsync(int id)
    {
        var fund = await db.Funds.FindAsync(id) ?? throw new NotFoundException();
        if (await db.Tariffs.AnyAsync(t => t.FundId == id) || await db.Expenses.AnyAsync(e => e.FundId == id))
            throw new BusinessRuleException("Фондът се използва от тарифи или разходи и не може да бъде изтрит.");
        db.Funds.Remove(fund);
        await db.SaveChangesAsync();
        return fund.BuildingId;
    }
}
