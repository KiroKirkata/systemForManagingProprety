using Condominium.Data;
using Condominium.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominium.Services.Notifications;

public class NotificationService(ApplicationDbContext db) : INotificationService
{
    public Task<List<NotificationRow>> ListAsync(string userId)
        => db.Notifications.AsNoTracking().Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).Take(100)
            .Select(n => new NotificationRow(n.Id, n.Message, n.Link, n.CreatedAt, n.IsRead)).ToListAsync();

    public Task<int> UnreadCountAsync(string userId) => db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    // Returns the notification's link so the user can be taken to it.
    public async Task<string?> MarkReadAsync(string userId, int id)
    {
        var n = await db.Notifications.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId) ?? throw new NotFoundException();
        n.IsRead = true;
        await db.SaveChangesAsync();
        return n.Link;
    }

    public Task MarkAllReadAsync(string userId)
        => db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
}
