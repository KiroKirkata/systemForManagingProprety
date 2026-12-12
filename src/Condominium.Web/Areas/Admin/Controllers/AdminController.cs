using Condominium.Data;
using Condominium.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Condominium.Web.Areas.Admin.Controllers;

// Everything in the Admin area is for administrators only.
[Area("Admin"), Authorize(Roles = Roles.Administrator)]
public abstract class AdminController : AppController;
