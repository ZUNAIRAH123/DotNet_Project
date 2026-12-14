using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.Services;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class ProductsController : AdminController
{
    private readonly ApplicationDbContext _db;
    private readonly IImageStorage _images;

    public ProductsController(ApplicationDbContext db, IImageStorage images)
    {
        _db = db;
        _images = images;
    }

    public async Task<IActionResult> Index() => View(await _db.Products.AsNoTracking()
        .Include(p => p.Category).OrderBy(p => p.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        var model = new ProductFormViewModel();
        if (id is not null)
        {
            var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (p is null) return NotFound();
            model = new ProductFormViewModel
            {
                Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, Stock = p.Stock,
                CategoryId = p.CategoryId, IsActive = p.IsActive, ExistingImagePath = p.ImagePath
            };
        }
        model.Categories = await CategoriesAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        var product = model.Id == 0 ? new Product() : await _db.Products.FirstOrDefaultAsync(p => p.Id == model.Id);
        if (product is null) return NotFound();

        if (model.CategoryId is not null && !await _db.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Select a category.");

        string? newImage = null;
        if (ModelState.IsValid && model.Image is not null)
        {
            var (path, error) = await _images.SaveAsync(model.Image);
            if (error is not null) ModelState.AddModelError(nameof(model.Image), error);
            newImage = path;
        }

        if (!ModelState.IsValid)
        {
            model.ExistingImagePath = product.ImagePath;
            model.Categories = await CategoriesAsync();
            return View(model);
        }

        product.Name = model.Name.Trim();
        product.Description = model.Description.Trim();
        product.Price = model.Price!.Value;
        product.Stock = model.Stock!.Value;
        product.CategoryId = model.CategoryId!.Value;
        product.IsActive = model.IsActive;

        var oldImage = product.ImagePath;
        if (newImage is not null) product.ImagePath = newImage;
        if (model.Id == 0) _db.Products.Add(product);

        await _db.SaveChangesAsync();
        if (newImage is not null) _images.Delete(oldImage);

        this.Success("Product saved.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return NotFound();

        if (await _db.OrderItems.AnyAsync(i => i.ProductId == id))
        {
            // Keep order history intact: hide instead of deleting.
            product.IsActive = false;
            await _db.SaveChangesAsync();
            this.Success("This product has orders, so it was hidden from the store instead of deleted.");
        }
        else
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            _images.Delete(product.ImagePath);
            this.Success("Product deleted.");
        }
        return RedirectToAction(nameof(Index));
    }

    private Task<List<Category>> CategoriesAsync() => _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
}
