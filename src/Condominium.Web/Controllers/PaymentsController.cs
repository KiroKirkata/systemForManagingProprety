using Condominium.Models;
using Condominium.Services;
using Condominium.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominium.Web.Controllers;

public class PaymentsController(IPaymentService payments, IAccessScope scope, TimeProvider clock) : AppController
{
    public async Task<IActionResult> Index() => View(await payments.ListAsync(Access));

    [HttpGet, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create(int? apartmentId)
    {
        await FillApartments();
        return View(new PaymentInputModel { ApartmentId = apartmentId ?? 0, PaidOn = LocalTime.Today(clock) });
    }

    [HttpPost, Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create(PaymentInputModel input)
    {
        if (!ModelState.IsValid) { await FillApartments(); return View(input); }
        return await Run(async () =>
        {
            var r = await payments.RecordAsync(Access, input);
            Success($"Плащането е отчетено. Разпределени по задължения: {r.Allocated:F2}." +
                (r.Credit > 0 ? $" Кредит (надплащане): {r.Credit:F2}." : $" Оставащо задължение: {Math.Max(r.NewBalance, 0):F2}."));
            return RedirectToAction("Details", "Apartments", new { id = input.ApartmentId });
        }, async () => { await FillApartments(); return View(input); });
    }

    private async Task FillApartments()
        => ViewBag.Apartments = new SelectList(await scope.ManagedApartmentOptionsAsync(Access), nameof(SelectOption.Id), nameof(SelectOption.Text));
}
