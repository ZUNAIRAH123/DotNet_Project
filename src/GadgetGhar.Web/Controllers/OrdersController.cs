using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IOrderService _orders;

    public OrdersController(ApplicationDbContext db, IOrderService orders)
    {
        _db = db;
        _orders = orders;
    }

    public async Task<IActionResult> Index() => View(await _db.Orders.AsNoTracking()
        .Include(o => o.Payment)
        .Where(o => o.UserId == User.UserId())
        .OrderByDescending(o => o.OrderDate).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders.AsNoTracking().Include(o => o.Items).Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == User.UserId());
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _orders.CancelByCustomerAsync(User.UserId(), id);
        if (result.Succeeded) this.Success("Order cancelled.");
        else this.Error(result.Error!);
        return RedirectToAction(nameof(Details), new { id });
    }
}
