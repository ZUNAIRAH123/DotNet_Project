using GadgetGhar.Web.Data;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class HomeController : AdminController
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(new DashboardViewModel
    {
        Customers = await _db.UserRoles.CountAsync(ur => _db.Roles.Any(r => r.Id == ur.RoleId && r.Name == Roles.Customer)),
        Products = await _db.Products.CountAsync(),
        Orders = await _db.Orders.CountAsync(),
        PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
        // Sales = value of all orders that were not cancelled.
        TotalSales = await _db.Payments.Where(p => p.Status != PaymentStatus.Cancelled)
            .SumAsync(p => (decimal?)p.Amount) ?? 0,
        RecentOrders = await _db.Orders.AsNoTracking().Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate).Take(5).ToListAsync(),
        LowStock = await _db.Products.AsNoTracking().Where(p => p.IsActive && p.Stock <= 5)
            .OrderBy(p => p.Stock).Take(8).ToListAsync()
    });
}
