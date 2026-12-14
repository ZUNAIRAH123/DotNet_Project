using GadgetGhar.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        var newest = await _db.Products.AsNoTracking().Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt).Take(4).ToListAsync();
        return View(newest);
    }

    [ResponseCache(NoStore = true, Duration = 0)]
    [IgnoreAntiforgeryToken]
    public IActionResult Error() => View();

    [Route("Home/Status/{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int code) => View(code);
}
