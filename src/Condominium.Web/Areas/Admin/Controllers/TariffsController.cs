using Condominium.Models;
using Condominium.Services.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Areas.Admin.Controllers;

public class TariffsController(ITariffAdminService tariffs) : AdminController
{
    public async Task<IActionResult> Index() => View(await tariffs.ListAsync());

    [HttpGet]
    public Task<IActionResult> Edit(int? id) => Query(async () =>
    {
        await Fill();
        return View(id is null ? new TariffInputModel { EffectiveFrom = DateOnly.FromDateTime(DateTime.Today) } : await tariffs.GetAsync(id.Value));
    });

    [HttpPost]
    public async Task<IActionResult> Edit(TariffInputModel input)
    {
        if (!ModelState.IsValid) { await Fill(); return View(input); }
        return await Run(async () =>
        {
            await tariffs.SaveAsync(input);
            Success("Тарифата е записана.");
            return RedirectToAction(nameof(Index));
        }, async () => { await Fill(); return View(input); });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try { await tariffs.DeleteAsync(id); Success("Тарифата е изтрита."); }
        catch (Services.BusinessRuleException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    private async Task Fill()
    {
        ViewBag.Buildings = new SelectList(await tariffs.BuildingOptionsAsync(), nameof(SelectOption.Id), nameof(SelectOption.Text));
        ViewBag.Funds = new SelectList(await tariffs.FundOptionsAsync(), nameof(SelectOption.Id), nameof(SelectOption.Text));
        ViewBag.Methods = new SelectList(new[]
        {
            new SelectOption(1, "На апартамент (фиксирана сума)"),
            new SelectOption(2, "На живущ (ставка × брой живущи)"),
            new SelectOption(3, "По идеални части (ставка × % идеални части)")
        }, nameof(SelectOption.Id), nameof(SelectOption.Text));
    }
}
