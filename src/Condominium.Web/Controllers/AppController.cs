using System.Security.Claims;
using Condominium.Data;
using Condominium.Models;
using Condominium.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Controllers;

// Base for all signed-in pages: every action requires one of the three roles.
[Authorize(Roles = Roles.Resident + "," + Roles.Manager + "," + Roles.Administrator)]
public abstract class AppController : Controller
{
    public const string ManagerRoles = Roles.Manager + "," + Roles.Administrator;

    // Built only from the authenticated cookie's claims, never from request data.
    protected UserAccess Access => new(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Липсва идентификатор на потребителя."),
        User.IsInRole(Roles.Administrator), User.IsInRole(Roles.Manager));

    protected void Success(string message) => TempData["Success"] = message;

    // Runs a command; business-rule errors become validation messages, access errors become 403/404.
    protected async Task<IActionResult> Run(Func<Task<IActionResult>> action, Func<Task<IActionResult>> onError)
    {
        try
        {
            return await action();
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await onError();
        }
        catch (ForbiddenException)
        {
            return Forbid();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    protected async Task<IActionResult> Query(Func<Task<IActionResult>> action)
    {
        try { return await action(); }
        catch (ForbiddenException) { return Forbid(); }
        catch (NotFoundException) { return NotFound(); }
    }
}
