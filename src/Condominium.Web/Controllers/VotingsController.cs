using Condominium.Models;
using Condominium.Services;
using Condominium.Services.Votings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

public class VotingsController(IVotingService votings, IAccessScope scope, TimeProvider clock) : AppController
{
    public async Task<IActionResult> Index() => View(await votings.ListAsync(Access));

    public Task<IActionResult> Details(int id) => Query(async () => View(await votings.DetailsAsync(Access, id)));

    [HttpGet, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create()
    {
        await FillBuildings();
        var now = LocalTime.ToLocal(clock.GetUtcNow()).DateTime;
        var start = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
        return View(new VotingInputModel { OpensAt = start, ClosesAt = start.Date.AddDays(14).AddHours(18) });
    }

    [HttpPost, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create(VotingInputModel input)
    {
        if (!ModelState.IsValid) { await FillBuildings(); return View(input); }
        return await Run(async () =>
        {
            var id = await votings.CreateAsync(Access, input);
            Success("Гласуването е създадено. Живущите са уведомени.");
            return RedirectToAction(nameof(Details), new { id });
        }, async () => { await FillBuildings(); return View(input); });
    }

    [HttpPost]
    public async Task<IActionResult> Cast(CastVoteInputModel input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Изберете вариант за гласуване.";
            return RedirectToAction(nameof(Details), new { id = input.VotingId });
        }
        try
        {
            await votings.CastAsync(Access, input);
            Success("Гласът е записан.");
        }
        catch (BusinessRuleException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Details), new { id = input.VotingId });
    }

    private async Task FillBuildings()
        => ViewBag.Buildings = new SelectList(await scope.ManagedBuildingOptionsAsync(Access), nameof(SelectOption.Id), nameof(SelectOption.Text));
}
