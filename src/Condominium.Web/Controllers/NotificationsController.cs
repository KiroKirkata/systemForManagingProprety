using Condominium.Services.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Controllers;

public class NotificationsController(INotificationService notifications) : AppController
{
    public async Task<IActionResult> Index() => View(await notifications.ListAsync(Access.UserId));

    [HttpPost]
    public Task<IActionResult> Open(int id) => Query(async () =>
    {
        var link = await notifications.MarkReadAsync(Access.UserId, id);
        return link is not null && Url.IsLocalUrl(link) ? LocalRedirect(link) : RedirectToAction(nameof(Index));
    });

    [HttpPost]
    public async Task<IActionResult> MarkAll()
    {
        await notifications.MarkAllReadAsync(Access.UserId);
        return RedirectToAction(nameof(Index));
    }
}
