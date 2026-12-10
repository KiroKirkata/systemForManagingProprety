using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Events;

// Observer that turns domain events into in-app notifications for the affected users.
public class NotificationHandlers(ApplicationDbContext db, TimeProvider clock) :
    IDomainEventHandler<FeesGenerated>, IDomainEventHandler<PaymentRecorded>,
    IDomainEventHandler<IssueCreated>, IDomainEventHandler<IssueStatusChanged>,
    IDomainEventHandler<VotingCreated>, IDomainEventHandler<VotingClosed>,
    IDomainEventHandler<ResidentLinkRequested>, IDomainEventHandler<ResidentLinkDecided>
{
    public async Task HandleAsync(FeesGenerated e)
    {
        var users = await BuildingResidents(e.BuildingId);
        await Notify(users, $"Начислени са таксите за {e.Period:MM.yyyy}.", "/Fees");
    }

    public async Task HandleAsync(PaymentRecorded e)
    {
        var users = await db.Residents.Where(r => r.ApartmentId == e.ApartmentId && r.IsApproved).Select(r => r.UserId).ToListAsync();
        await Notify(users, $"Отчетено е плащане от {e.Amount:F2}.", $"/Apartments/Details/{e.ApartmentId}");
    }

    public async Task HandleAsync(IssueCreated e)
    {
        var issue = await db.Issues.Where(i => i.Id == e.IssueId)
            .Select(i => new { i.Title, i.Apartment.BuildingId, i.Apartment.Number }).SingleAsync();
        await Notify(await Managers(issue.BuildingId), $"Нов сигнал от ап. {issue.Number}: {issue.Title}", $"/Issues/Details/{e.IssueId}");
    }

    public async Task HandleAsync(IssueStatusChanged e)
    {
        var issue = await db.Issues.Where(i => i.Id == e.IssueId).Select(i => new { i.Title, i.Status, i.SubmittedById }).SingleAsync();
        await Notify([issue.SubmittedById], $"Сигналът „{issue.Title}“ е със статус „{Labels.Of(issue.Status)}“.", $"/Issues/Details/{e.IssueId}");
    }

    public async Task HandleAsync(VotingCreated e)
    {
        var voting = await db.Votings.Where(v => v.Id == e.VotingId).Select(v => new { v.Title, v.BuildingId, v.ClosesAt }).SingleAsync();
        await Notify(await BuildingResidents(voting.BuildingId),
            $"Ново гласуване: {voting.Title}. Срок: {LocalTime.Format(voting.ClosesAt)}.", $"/Votings/Details/{e.VotingId}");
    }

    public async Task HandleAsync(VotingClosed e)
    {
        var voting = await db.Votings.Where(v => v.Id == e.VotingId).Select(v => new { v.Title, v.BuildingId, v.ResultSummary }).SingleAsync();
        var users = (await BuildingResidents(voting.BuildingId)).Concat(await Managers(voting.BuildingId)).Distinct();
        await Notify(users, $"Гласуването „{voting.Title}“ приключи. {voting.ResultSummary}", $"/Votings/Details/{e.VotingId}");
    }

    public async Task HandleAsync(ResidentLinkRequested e)
    {
        var apartment = await db.Apartments.Where(a => a.Id == e.ApartmentId).Select(a => new { a.BuildingId, a.Number }).SingleAsync();
        await Notify(await Managers(apartment.BuildingId), $"Нова заявка за връзка с ап. {apartment.Number}.", "/Apartments/Links");
    }

    public async Task HandleAsync(ResidentLinkDecided e)
    {
        var number = await db.Apartments.Where(a => a.Id == e.ApartmentId).Select(a => a.Number).SingleAsync();
        await Notify([e.UserId], e.Approved
            ? $"Връзката Ви с ап. {number} е одобрена."
            : $"Заявката Ви за ап. {number} е отказана.", "/Apartments");
    }

    private Task<List<string>> BuildingResidents(int buildingId)
        => db.Residents.Where(r => r.Apartment.BuildingId == buildingId && r.IsApproved).Select(r => r.UserId).Distinct().ToListAsync();

    private Task<List<string>> Managers(int buildingId)
        => db.BuildingManagers.Where(m => m.BuildingId == buildingId).Select(m => m.UserId).ToListAsync();

    private async Task Notify(IEnumerable<string> userIds, string message, string link)
    {
        var now = clock.GetUtcNow();
        if (message.Length > 500) message = message[..500];
        foreach (var id in userIds.Distinct())
            db.Notifications.Add(new Notification { UserId = id, Message = message, Link = link, CreatedAt = now });
        await db.SaveChangesAsync();
    }
}
