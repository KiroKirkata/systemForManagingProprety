using Condominium.Data;
using Condominium.Services.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Controllers;

[AllowAnonymous]
public class HomeController(IDashboardService dashboard, UserManager<ApplicationUser> users) : AppController
{
    // Landing page for guests, financial dashboard for signed-in users.
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true) return View();
        var user = await users.GetUserAsync(User);
        if (user is null) return View();
        return View("Dashboard", await dashboard.GetAsync(Access, user.DisplayName));
    }

    public IActionResult Error() { Response.StatusCode = 500; return View(); }

    [Route("/Home/Status/{code:int}")]
    public IActionResult Status(int code) => code switch
    {
        404 => View("NotFound"),
        403 => View("Forbidden"),
        _ => View("Error")
    };
}
