using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class CustomersController : AdminController
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public CustomersController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _users.GetUsersInRoleAsync(Roles.Customer);
        var names = await _db.CustomerProfiles.AsNoTracking().ToDictionaryAsync(p => p.UserId, p => p.FullName);
        var orderCounts = await _db.Orders.GroupBy(o => o.UserId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        return View(customers.OrderBy(u => u.Email).Select(u => new CustomerRow
        {
            Id = u.Id,
            Name = names.GetValueOrDefault(u.Id, ""),
            Email = u.Email!,
            Phone = u.PhoneNumber,
            OrderCount = orderCounts.GetValueOrDefault(u.Id),
            IsBlocked = u.LockoutEnd > DateTimeOffset.UtcNow
        }).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> ToggleBlock(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null || !await _users.IsInRoleAsync(user, Roles.Customer)) return NotFound();

        var blocked = user.LockoutEnd > DateTimeOffset.UtcNow;
        await _users.SetLockoutEndDateAsync(user, blocked ? null : DateTimeOffset.UtcNow.AddYears(100));
        if (!blocked) await _users.UpdateSecurityStampAsync(user);   // ends existing sessions

        this.Success(blocked ? "Customer unblocked." : "Customer blocked.");
        return RedirectToAction(nameof(Index));
    }
}
