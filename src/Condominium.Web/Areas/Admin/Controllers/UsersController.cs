using Condominium.Models;
using Condominium.Services.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Areas.Admin.Controllers;

public class UsersController(IUserAdminService users) : AdminController
{
    public async Task<IActionResult> Index() => View(await users.ListAsync());

    [HttpGet]
    public Task<IActionResult> Edit(string id) => Query(async () => View(await users.GetAsync(id)));

    [HttpPost]
    public Task<IActionResult> Edit(UserEditModel model) => Run(async () =>
    {
        await users.SaveAsync(Access.UserId, model);
        Success("Правата на потребителя са записани.");
        return RedirectToAction(nameof(Index));
    }, async () =>
    {
        var fresh = await users.GetAsync(model.Id);
        model.Buildings = fresh.Buildings;
        model.Email = fresh.Email;
        model.DisplayName = fresh.DisplayName;
        return View(model);
    });
}
