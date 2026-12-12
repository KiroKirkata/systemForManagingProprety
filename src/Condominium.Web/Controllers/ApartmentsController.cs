using Condominium.Models;
using Condominium.Services.Apartments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

public class ApartmentsController(IApartmentService apartments, IResidentLinkService links) : AppController
{
    public async Task<IActionResult> Index()
    {
        ViewBag.MyRequests = await links.MyRequestsAsync(Access);
        return View(await apartments.ListAsync(Access));
    }

    public Task<IActionResult> Details(int id) => Query(async () => View(await apartments.DetailsAsync(Access, id)));

    [HttpGet]
    public async Task<IActionResult> RequestLink()
    {
        await FillApartments();
        return View(new LinkRequestInputModel());
    }

    [HttpPost]
    public async Task<IActionResult> RequestLink(LinkRequestInputModel input)
    {
        if (!ModelState.IsValid) { await FillApartments(); return View(input); }
        return await Run(async () =>
        {
            await links.RequestAsync(Access, input);
            Success("Заявката е изпратена към домоуправителя за одобрение.");
            return RedirectToAction(nameof(Index));
        }, async () => { await FillApartments(); return View(input); });
    }

    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Links() => View(await links.PendingAsync(Access));

    [HttpPost, Authorize(Roles = ManagerRoles)]
    public Task<IActionResult> Decide(int apartmentId, string userId, bool approve) => Run(async () =>
    {
        await links.DecideAsync(Access, apartmentId, userId, approve);
        Success(approve ? "Връзката е одобрена." : "Заявката е отказана.");
        return RedirectToAction(nameof(Links));
    }, async () => View(nameof(Links), await links.PendingAsync(Access)));

    private async Task FillApartments()
        => ViewBag.Apartments = new SelectList(await links.AllApartmentOptionsAsync(), nameof(SelectOption.Id), nameof(SelectOption.Text));
}
