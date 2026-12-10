using Condominium.Data;
using Condominium.Models;
using Condominium.Services.Events;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Issues;

// Issue lifecycle: New -> InProgress -> Resolved (only forward moves are allowed).
public class IssueService(ApplicationDbContext db, IAccessScope scope, IDomainEventPublisher events, TimeProvider clock) : IIssueService
{
    public async Task<List<IssueRow>> ListAsync(UserAccess access)
    {
        var ids = scope.VisibleApartments(access).Select(a => a.Id);
        return await Rows(db.Issues.Where(i => ids.Contains(i.ApartmentId)));
    }

    public async Task<IssueDetailsViewModel> DetailsAsync(UserAccess access, int id)
    {
        var ids = scope.VisibleApartments(access).Select(a => a.Id);
        var row = (await Rows(db.Issues.Where(i => i.Id == id && ids.Contains(i.ApartmentId)))).SingleOrDefault() ?? throw new NotFoundException();
        var issue = await db.Issues.AsNoTracking().Where(i => i.Id == id).Select(i => new { i.Description, i.Apartment.BuildingId }).SingleAsync();
        var canManage = await scope.CanManageBuildingAsync(access, issue.BuildingId);
        return new IssueDetailsViewModel
        {
            Issue = row, Description = issue.Description, CanManage = canManage,
            NextStatuses = canManage
                ? Enum.GetValues<IssueStatus>().Where(s => (int)s > row.Status).Select(s => new SelectOption((int)s, Labels.Of(s))).ToList()
                : []
        };
    }

    public async Task<int> CreateAsync(UserAccess access, IssueInputModel input)
    {
        var apartment = await scope.VisibleApartments(access).Where(a => a.Id == input.ApartmentId)
            .Select(a => new { a.Id }).SingleOrDefaultAsync() ?? throw new ForbiddenException();
        var issue = new Issue
        {
            ApartmentId = apartment.Id, SubmittedById = access.UserId, Title = input.Title.Trim(),
            Description = input.Description.Trim(), Status = IssueStatus.New, CreatedAt = clock.GetUtcNow()
        };
        db.Issues.Add(issue);
        await db.SaveChangesAsync();
        await events.PublishAsync(new IssueCreated(issue.Id));
        return issue.Id;
    }

    public async Task ChangeStatusAsync(UserAccess access, int id, int newStatus)
    {
        var issue = await db.Issues.Include(i => i.Apartment).SingleOrDefaultAsync(i => i.Id == id) ?? throw new NotFoundException();
        await scope.EnsureCanManageBuildingAsync(access, issue.Apartment.BuildingId);
        if (!Enum.IsDefined(typeof(IssueStatus), newStatus)) throw new BusinessRuleException("Невалиден статус.");
        var status = (IssueStatus)newStatus;
        if (status <= issue.Status)
            throw new BusinessRuleException($"Статусът може да се промени само напред (текущ: „{Labels.Of(issue.Status)}“).");
        issue.Status = status;
        await db.SaveChangesAsync();
        await events.PublishAsync(new IssueStatusChanged(issue.Id));
    }

    private static async Task<List<IssueRow>> Rows(IQueryable<Issue> query)
    {
        var rows = await query.AsNoTracking().OrderByDescending(i => i.CreatedAt)
            .Select(i => new { i.Id, i.ApartmentId, Building = i.Apartment.Building.Name, Apartment = i.Apartment.Number, i.Title,
                i.Status, i.CreatedAt, SubmittedBy = i.SubmittedBy.DisplayName }).ToListAsync();
        return rows.Select(i => new IssueRow(i.Id, i.ApartmentId, i.Building, i.Apartment, i.Title, (int)i.Status, Labels.Of(i.Status),
            i.CreatedAt, i.SubmittedBy)).ToList();
    }
}
