using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Events;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Votings;

// One vote per apartment (not per user), weighted, accepted only until the deadline.
// Only an approved link of kind "Owner" gives the right to vote (registration alone does not).
public class VotingService(ApplicationDbContext db, IAccessScope scope, VoteWeightCalculator weights,
    IDomainEventPublisher events, TimeProvider clock) : IVotingService
{
    public async Task<List<VotingRow>> ListAsync(UserAccess access)
    {
        await CloseExpiredAsync();
        var buildings = VisibleBuildings(access);
        return await Rows(db.Votings.Where(v => buildings.Contains(v.BuildingId)));
    }

    public async Task<VotingDetailsViewModel> DetailsAsync(UserAccess access, int id)
    {
        await CloseExpiredAsync();
        var buildings = VisibleBuildings(access);
        var row = (await Rows(db.Votings.Where(v => v.Id == id && buildings.Contains(v.BuildingId)))).SingleOrDefault()
            ?? throw new NotFoundException();
        var voting = await db.Votings.AsNoTracking().SingleAsync(v => v.Id == id);
        var apartments = await db.Apartments.AsNoTracking().Where(a => a.BuildingId == voting.BuildingId).ToListAsync();
        var votes = await db.Votes.AsNoTracking().Where(v => v.VotingId == id).ToListAsync();
        var result = VotingResultCalculator.Calculate(votes.Select(v => (v.Choice, v.WeightPercent)),
            voting.QuorumPercent, voting.MajorityPercent, apartments.Count);

        var ownerIds = await db.Residents.Where(r => r.UserId == access.UserId && r.IsApproved && r.Kind == OccupancyKind.Owner
            && r.Apartment.BuildingId == voting.BuildingId).Select(r => r.ApartmentId).ToListAsync();
        var mine = apartments.Where(a => ownerIds.Contains(a.Id)).OrderBy(a => a.Number).Select(a =>
        {
            var vote = votes.SingleOrDefault(v => v.ApartmentId == a.Id);
            return new VoterApartment(a.Id, a.Number, vote?.WeightPercent ?? weights.WeightPercent(voting.WeightMethod, a, apartments),
                vote is null ? null : Labels.Of(vote.Choice));
        }).ToList();

        return new VotingDetailsViewModel
        {
            Voting = row, RuleDescription = voting.RuleDescription, QuorumPercent = voting.QuorumPercent,
            MajorityPercent = voting.MajorityPercent, WeightMethodText = Labels.Of(voting.WeightMethod),
            Result = result, ResultSummary = voting.ResultSummary, MyApartments = mine,
            IsOpenForVoting = IsOpen(voting, clock.GetUtcNow())
        };
    }

    public async Task<int> CreateAsync(UserAccess access, VotingInputModel input)
    {
        await scope.EnsureCanManageBuildingAsync(access, input.BuildingId);
        if (input.OpensAt is null || input.ClosesAt is null) throw new BusinessRuleException("Въведете начало и срок.");
        if (!Enum.IsDefined(typeof(VoteWeightMethod), input.WeightMethod)) throw new BusinessRuleException("Изберете тежест на гласа.");
        var opens = LocalTime.FromLocal(input.OpensAt.Value);
        var closes = LocalTime.FromLocal(input.ClosesAt.Value);
        if (closes <= opens) throw new BusinessRuleException("Срокът трябва да е след началото.");
        if (closes <= clock.GetUtcNow()) throw new BusinessRuleException("Срокът трябва да е в бъдещето.");
        if (!await db.Apartments.AnyAsync(a => a.BuildingId == input.BuildingId)) throw new BusinessRuleException("Сградата няма апартаменти.");

        var voting = new Voting
        {
            BuildingId = input.BuildingId, Title = input.Title.Trim(), RuleDescription = input.RuleDescription.Trim(),
            OpensAt = opens, ClosesAt = closes, QuorumPercent = input.QuorumPercent, MajorityPercent = input.MajorityPercent,
            WeightMethod = (VoteWeightMethod)input.WeightMethod, CreatedById = access.UserId
        };
        db.Votings.Add(voting);
        await db.SaveChangesAsync();
        await events.PublishAsync(new VotingCreated(voting.Id));
        return voting.Id;
    }

    public async Task CastAsync(UserAccess access, CastVoteInputModel input)
    {
        var voting = await db.Votings.SingleOrDefaultAsync(v => v.Id == input.VotingId) ?? throw new NotFoundException();
        if (!Enum.IsDefined(typeof(VoteChoice), input.Choice)) throw new BusinessRuleException("Изберете вариант за гласуване.");
        var now = clock.GetUtcNow();
        if (!IsOpen(voting, now))
            throw new BusinessRuleException(now < voting.OpensAt ? "Гласуването още не е започнало." : "Срокът за гласуване е изтекъл.");
        var isOwner = await db.Residents.AnyAsync(r => r.UserId == access.UserId && r.ApartmentId == input.ApartmentId
            && r.IsApproved && r.Kind == OccupancyKind.Owner && r.Apartment.BuildingId == voting.BuildingId);
        if (!isOwner) throw new BusinessRuleException("Само одобрен собственик на апартамент от сградата може да гласува.");
        if (await db.Votes.AnyAsync(v => v.VotingId == voting.Id && v.ApartmentId == input.ApartmentId))
            throw new BusinessRuleException("За този апартамент вече е гласувано.");

        var apartments = await db.Apartments.Where(a => a.BuildingId == voting.BuildingId).ToListAsync();
        var apartment = apartments.Single(a => a.Id == input.ApartmentId);
        db.Votes.Add(new Vote
        {
            VotingId = voting.Id, ApartmentId = apartment.Id, BuildingId = voting.BuildingId, CastById = access.UserId,
            Choice = (VoteChoice)input.Choice, CastAt = now,
            WeightPercent = weights.WeightPercent(voting.WeightMethod, apartment, apartments)
        });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { throw new BusinessRuleException("За този апартамент вече е гласувано."); }
    }

    // Closes every voting whose deadline has passed and stores its result. Called by a background job and on reading.
    public async Task<int> CloseExpiredAsync()
    {
        var now = clock.GetUtcNow();
        var expired = await db.Votings.Where(v => !v.IsClosed && v.ClosesAt <= now).ToListAsync();
        foreach (var voting in expired)
        {
            var votes = await db.Votes.Where(v => v.VotingId == voting.Id).Select(v => new { v.Choice, v.WeightPercent }).ToListAsync();
            var total = await db.Apartments.CountAsync(a => a.BuildingId == voting.BuildingId);
            var result = VotingResultCalculator.Calculate(votes.Select(v => (v.Choice, v.WeightPercent)),
                voting.QuorumPercent, voting.MajorityPercent, total);
            voting.IsClosed = true;
            voting.ResultSummary = VotingResultCalculator.Summary(result);
        }
        if (expired.Count == 0) return 0;
        await db.SaveChangesAsync();
        foreach (var voting in expired) await events.PublishAsync(new VotingClosed(voting.Id));
        return expired.Count;
    }

    private static bool IsOpen(Voting v, DateTimeOffset now) => !v.IsClosed && now >= v.OpensAt && now < v.ClosesAt;

    private IQueryable<int> VisibleBuildings(UserAccess access)
    {
        var managed = scope.ManagedBuildingIds(access);
        var own = scope.VisibleBuildingIds(access);
        return db.Buildings.Where(b => managed.Contains(b.Id) || own.Contains(b.Id)).Select(b => b.Id);
    }

    private async Task<List<VotingRow>> Rows(IQueryable<Voting> query)
    {
        var now = clock.GetUtcNow();
        var rows = await query.AsNoTracking().OrderByDescending(v => v.ClosesAt)
            .Select(v => new { v.Id, v.BuildingId, Building = v.Building.Name, v.Title, v.OpensAt, v.ClosesAt, v.IsClosed }).ToListAsync();
        return rows.Select(v => new VotingRow(v.Id, v.BuildingId, v.Building, v.Title, v.OpensAt, v.ClosesAt, v.IsClosed,
            v.IsClosed || now >= v.ClosesAt ? "Приключило" : now < v.OpensAt ? "Предстои" : "Отворено")).ToList();
    }
}
