using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class ReviewsController : AdminController
{
    private readonly ApplicationDbContext _db;
    public ReviewsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Reviews.AsNoTracking()
        .Include(r => r.Product).Include(r => r.User)
        .OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> ToggleHidden(int id)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        if (review is null) return NotFound();
        review.IsHidden = !review.IsHidden;
        await _db.SaveChangesAsync();
        this.Success(review.IsHidden ? "Review hidden." : "Review visible again.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        if (review is null) return NotFound();
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        this.Success("Review deleted.");
        return RedirectToAction(nameof(Index));
    }
}
