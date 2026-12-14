using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

public class ProductsController : Controller
{
    private const int PageSize = 9;
    private readonly ApplicationDbContext _db;
    public ProductsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? categoryId, string? sort, int page = 1)
    {
        var query = _db.Products.AsNoTracking().Include(p => p.Category).Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term));   // parameterised by EF Core
        }
        if (categoryId is not null) query = query.Where(p => p.CategoryId == categoryId);

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
        };

        var count = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        return View(new ProductListViewModel
        {
            Products = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(),
            Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            Search = search, CategoryId = categoryId, Sort = sort, Page = page, TotalPages = totalPages
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products.AsNoTracking().Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        if (product is null) return NotFound();

        var reviews = await _db.Reviews.AsNoTracking()
            .Include(r => r.User!).ThenInclude(u => u.Profile)
            .Where(r => r.ProductId == id && !r.IsHidden)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();

        return View(new ProductDetailsViewModel
        {
            Product = product,
            Reviews = reviews,
            AverageRating = reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating),
            CanReview = User.IsInRole(Roles.Customer) && await CanReviewAsync(User.UserId(), id),
            NewReview = new ReviewViewModel { ProductId = id }
        });
    }

    [HttpPost, Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> AddReview([Bind(Prefix = "NewReview")] ReviewViewModel model)
    {
        if (!ModelState.IsValid)
            this.Error("Please give a rating (1-5) and a comment of at least 5 characters.");
        else if (!await CanReviewAsync(User.UserId(), model.ProductId))
            this.Error("You can review a product once, after it has been delivered to you.");
        else
        {
            _db.Reviews.Add(new Review
            {
                ProductId = model.ProductId, UserId = User.UserId(),
                Rating = model.Rating, Comment = model.Comment.Trim()
            });
            await _db.SaveChangesAsync();
            this.Success("Thank you for your review.");
        }
        return RedirectToAction(nameof(Details), new { id = model.ProductId });
    }

    private async Task<bool> CanReviewAsync(string userId, int productId)
    {
        var purchased = await _db.OrderItems.AnyAsync(i => i.ProductId == productId
            && i.Order!.UserId == userId && i.Order.Status == OrderStatus.Delivered);
        return purchased && !await _db.Reviews.AnyAsync(r => r.ProductId == productId && r.UserId == userId);
    }
}
