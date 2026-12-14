using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Areas.Admin.Controllers;

public class CategoriesController : AdminController
{
    private readonly ApplicationDbContext _db;
    public CategoriesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Categories.AsNoTracking()
        .Include(c => c.Products).OrderBy(c => c.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return View(new CategoryFormViewModel());
        var c = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : View(new CategoryFormViewModel { Id = c.Id, Name = c.Name, Description = c.Description });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var name = model.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name && c.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        var category = model.Id == 0 ? new Category() : await _db.Categories.FirstOrDefaultAsync(c => c.Id == model.Id);
        if (category is null) return NotFound();

        category.Name = name;
        category.Description = model.Description;
        if (model.Id == 0) _db.Categories.Add(category);

        await _db.SaveChangesAsync();
        this.Success("Category saved.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();

        if (await _db.Products.AnyAsync(p => p.CategoryId == id))
            this.Error("Move or delete this category's products first.");
        else
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            this.Success("Category deleted.");
        }
        return RedirectToAction(nameof(Index));
    }
}
