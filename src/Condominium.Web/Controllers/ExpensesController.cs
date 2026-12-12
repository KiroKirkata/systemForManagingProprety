using Condominium.Models;
using Condominium.Services;
using Condominium.Services.Expenses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

[Authorize(Roles = ManagerRoles)]
public class ExpensesController(IExpenseService expenses, TimeProvider clock) : AppController
{
    public async Task<IActionResult> Index() => View(await expenses.ListAsync(Access));

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await FillFunds();
        return View(new ExpenseInputModel { Date = LocalTime.Today(clock) });
    }

    [HttpPost]
    public async Task<IActionResult> Create(ExpenseInputModel input)
    {
        if (!ModelState.IsValid) { await FillFunds(); return View(input); }
        return await Run(async () =>
        {
            await expenses.CreateAsync(Access, input);
            Success("Разходът е въведен.");
            return RedirectToAction(nameof(Index));
        }, async () => { await FillFunds(); return View(input); });
    }

    private async Task FillFunds()
        => ViewBag.Funds = new SelectList(await expenses.FundOptionsAsync(Access), nameof(SelectOption.Id), nameof(SelectOption.Text));
}
