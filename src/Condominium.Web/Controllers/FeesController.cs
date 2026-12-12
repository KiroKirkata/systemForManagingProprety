using Condominium.Models;
using Condominium.Services;
using Condominium.Services.Fees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

public class FeesController(IBillingService billing, IAccessScope scope, TimeProvider clock) : AppController
{
    public async Task<IActionResult> Index(bool unpaid = false)
    {
        ViewBag.OnlyUnpaid = unpaid;
        return View(await billing.ListAsync(Access, unpaid));
    }

    [HttpGet, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Generate()
    {
        await FillBuildings();
        var today = LocalTime.Today(clock);
        return View(new GenerateFeesInputModel { Period = $"{today:yyyy-MM}" });
    }

    [HttpPost, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Generate(GenerateFeesInputModel input)
    {
        if (!ModelState.IsValid) { await FillBuildings(); return View(input); }
        var period = DateOnly.ParseExact(input.Period + "-01", "yyyy-MM-dd");
        return await Run(async () =>
        {
            var result = await billing.GenerateAsync(Access, input.BuildingId, period, input.DueDay);
            Success($"Начислени са {result.Created} такси за {result.Period:MM.yyyy}." +
                (result.AlreadyExisting > 0 ? $" Пропуснати (вече начислени): {result.AlreadyExisting}." : "") +
                (result.SkippedZero > 0 ? $" Пропуснати с нулева сума: {result.SkippedZero}." : ""));
            return RedirectToAction(nameof(Index));
        }, async () => { await FillBuildings(); return View(input); });
    }

    private async Task FillBuildings()
        => ViewBag.Buildings = new SelectList(await scope.ManagedBuildingOptionsAsync(Access), nameof(SelectOption.Id), nameof(SelectOption.Text));
}
