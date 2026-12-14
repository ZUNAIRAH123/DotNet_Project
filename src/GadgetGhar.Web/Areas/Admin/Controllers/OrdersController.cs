using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class OrdersController : AdminController
{
    private readonly ApplicationDbContext _db;
    private readonly IOrderService _orders;

    public OrdersController(ApplicationDbContext db, IOrderService orders)
    {
        _db = db;
        _orders = orders;
    }

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var query = _db.Orders.AsNoTracking().Include(o => o.Payment).AsQueryable();
        if (status is not null) query = query.Where(o => o.Status == status);
        ViewBag.Status = status;
        return View(await query.OrderByDescending(o => o.OrderDate).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders.AsNoTracking()
            .Include(o => o.Items).Include(o => o.Payment).Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
    {
        var result = await _orders.ChangeStatusAsync(id, status);
        if (result.Succeeded) this.Success($"Order marked as {status}.");
        else this.Error(result.Error!);
        return RedirectToAction(nameof(Details), new { id });
    }
}
