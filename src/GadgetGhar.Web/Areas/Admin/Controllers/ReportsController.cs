using GadgetGhar.Web.Data;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class ReportsController : AdminController
{
    private readonly ApplicationDbContext _db;
    public ReportsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        // Dates are entered in Pakistan time (UTC+5).
        var today = DateTime.UtcNow.AddHours(5).Date;
        var start = (from ?? today.AddDays(-29)).Date;
        var end = (to ?? today).Date;
        if (end < start) (start, end) = (end, start);
        var startUtc = start.AddHours(-5);
        var endUtc = end.AddDays(1).AddHours(-5);

        var orders = await _db.Orders.AsNoTracking().Include(o => o.Items).Include(o => o.Payment)
            .Where(o => o.OrderDate >= startUtc && o.OrderDate < endUtc).ToListAsync();
        var sold = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        return View(new SalesReportViewModel
        {
            From = start,
            To = end,
            Daily = sold.GroupBy(o => o.OrderDate.AddHours(5).Date).OrderBy(g => g.Key)
                .Select(g => new DailySales(g.Key, g.Count(), g.Sum(o => o.Payment!.Amount))).ToList(),
            // Product-wise figures exclude delivery charges.
            ByProduct = sold.SelectMany(o => o.Items).GroupBy(i => i.ProductName)
                .Select(g => new ProductSales(g.Key, g.Sum(i => i.Quantity), g.Sum(i => i.UnitPrice * i.Quantity)))
                .OrderByDescending(p => p.Amount).ToList(),
            ByStatus = orders.GroupBy(o => o.Status).OrderBy(g => g.Key)
                .Select(g => new StatusCount(g.Key, g.Count())).ToList()
        });
    }
}
