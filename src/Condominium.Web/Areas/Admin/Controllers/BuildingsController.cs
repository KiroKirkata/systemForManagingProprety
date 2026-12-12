using Condominium.Models;
using Condominium.Services.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Areas.Admin.Controllers;

public class BuildingsController(IBuildingAdminService buildings) : AdminController
{
    public async Task<IActionResult> Index() => View(await buildings.ListAsync());

    public Task<IActionResult> Details(int id) => Query(async () => View(await buildings.DetailsAsync(id)));

    [HttpGet]
    public Task<IActionResult> Edit(int? id) => Query(async () => View(id is null ? new BuildingInputModel() : await buildings.GetAsync(id.Value)));

    [HttpPost]
    public async Task<IActionResult> Edit(BuildingInputModel input)
    {
        if (!ModelState.IsValid) return View(input);
        return await Run(async () =>
        {
            var id = await buildings.SaveAsync(input);
            Success("Сградата е записана.");
            return RedirectToAction(nameof(Details), new { id });
        }, () => Task.FromResult<IActionResult>(View(input)));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await buildings.DeleteAsync(id);
            Success("Сградата е изтрита.");
            return RedirectToAction(nameof(Index));
        }
        catch (Services.BusinessRuleException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public Task<IActionResult> Apartment(int? id, int buildingId) => Query(async () =>
        View(id is null ? new ApartmentInputModel { BuildingId = buildingId } : await buildings.GetApartmentAsync(id.Value)));

    [HttpPost]
    public async Task<IActionResult> Apartment(ApartmentInputModel input)
    {
        if (!ModelState.IsValid) return View(input);
        return await Run(async () =>
        {
            await buildings.SaveApartmentAsync(input);
            Success("Апартаментът е записан.");
            return RedirectToAction(nameof(Details), new { id = input.BuildingId });
        }, () => Task.FromResult<IActionResult>(View(input)));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteApartment(int id, int buildingId)
    {
        try
        {
            await buildings.DeleteApartmentAsync(id);
            Success("Апартаментът е изтрит.");
        }
        catch (Services.BusinessRuleException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = buildingId });
    }

    [HttpPost]
    public async Task<IActionResult> AddFund(FundInputModel input)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Въведете име на фонда (до 100 знака).";
        else
        {
            try { await buildings.AddFundAsync(input); Success("Фондът е добавен."); }
            catch (Services.BusinessRuleException ex) { TempData["Error"] = ex.Message; }
        }
        return RedirectToAction(nameof(Details), new { id = input.BuildingId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteFund(int id, int buildingId)
    {
        try { await buildings.DeleteFundAsync(id); Success("Фондът е изтрит."); }
        catch (Services.BusinessRuleException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id = buildingId });
    }
}
