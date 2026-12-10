using Condominium.Models;

namespace Condominium.Services.Notifications;

public interface INotificationService
{
    Task<List<NotificationRow>> ListAsync(string userId);
    Task<int> UnreadCountAsync(string userId);
    Task<string?> MarkReadAsync(string userId, int id);
    Task MarkAllReadAsync(string userId);
}
