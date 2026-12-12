using Condominium.Models;
using Condominium.Services;
using Condominium.Services.Issues;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

public class IssuesController(IIssueService issues, IAccessScope scope) : AppController
{
    public async Task<IActionResult> Index() => View(await issues.ListAsync(Access));

    public Task<IActionResult> Details(int id) => Query(async () => View(await issues.DetailsAsync(Access, id)));

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await FillApartments();
        return View(new IssueInputModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(IssueInputModel input)
    {
        if (!ModelState.IsValid) { await FillApartments(); return View(input); }
        return await Run(async () =>
        {
            var id = await issues.CreateAsync(Access, input);
            Success("Сигналът е подаден. Домоуправителят е уведомен.");
            return RedirectToAction(nameof(Details), new { id });
        }, async () => { await FillApartments(); return View(input); });
    }

    [HttpPost, Authorize(Roles = ManagerRoles)]
    public Task<IActionResult> ChangeStatus(int id, int status) => Run(async () =>
    {
        await issues.ChangeStatusAsync(Access, id, status);
        Success("Статусът е променен. Подателят е уведомен.");
        return RedirectToAction(nameof(Details), new { id });
    }, async () => View(nameof(Details), await issues.DetailsAsync(Access, id)));

    // Residents report for their own apartments; managers may also report for apartments they manage.
    private async Task FillApartments()
    {
        var own = await scope.OwnApartmentOptionsAsync(Access);
        var managed = await scope.ManagedApartmentOptionsAsync(Access);
        var all = own.Concat(managed).DistinctBy(o => o.Id).ToList();
        ViewBag.Apartments = new SelectList(all, nameof(SelectOption.Id), nameof(SelectOption.Text));
    }
}
