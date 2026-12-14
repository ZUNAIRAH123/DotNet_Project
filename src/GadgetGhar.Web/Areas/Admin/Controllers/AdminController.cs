using GadgetGhar.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

/// <summary>Base class: every admin controller inherits the area and the role restriction.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public abstract class AdminController : Controller
{
}
