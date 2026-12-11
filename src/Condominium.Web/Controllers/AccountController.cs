using Condominium.Data;
using Condominium.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Controllers;

// Sign in, registration and sign out with ASP.NET Core Identity. New users get the Resident role
// and must then request a link to their apartment, which the manager approves.
[AllowAnonymous]
public class AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginInputModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginInputModel input, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(input);
        var result = await signIn.PasswordSignInAsync(input.Email, input.Password, input.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Профилът е временно заключен след няколко неуспешни опита. Опитайте отново по-късно."
            : "Грешен имейл или парола.");
        return View(input);
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterInputModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterInputModel input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = new ApplicationUser { UserName = input.Email.Trim(), Email = input.Email.Trim(), DisplayName = input.DisplayName.Trim() };
        var result = await users.CreateAsync(user, input.Password);
        if (result.Succeeded) result = await users.AddToRoleAsync(user, Roles.Resident);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(input);
        }
        await signIn.SignInAsync(user, isPersistent: false);
        TempData["Success"] = "Регистрацията е успешна. Заявете връзка с Вашия апартамент.";
        return RedirectToAction("RequestLink", "Apartments");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("~/Views/Home/Forbidden.cshtml");
    }
}
