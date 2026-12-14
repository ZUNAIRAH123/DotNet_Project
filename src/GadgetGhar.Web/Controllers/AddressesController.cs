using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Models;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class AddressesController : Controller
{
    private readonly ApplicationDbContext _db;
    public AddressesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Addresses.AsNoTracking()
        .Where(a => a.UserId == User.UserId())
        .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).ToListAsync());

    // GET /Addresses/Edit      -> new address
    // GET /Addresses/Edit/5    -> existing address
    [HttpGet]
    public async Task<IActionResult> Edit(int? id, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (id is null) return View(new AddressViewModel());

        var a = await _db.Addresses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.UserId());
        if (a is null) return NotFound();

        return View(new AddressViewModel
        {
            Id = a.Id, RecipientName = a.RecipientName, Phone = a.Phone, Street = a.Street,
            City = a.City, Province = a.Province, PostalCode = a.PostalCode, IsDefault = a.IsDefault
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(AddressViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var userId = User.UserId();
        var all = await _db.Addresses.Where(a => a.UserId == userId).ToListAsync();
        Address address;
        if (model.Id == 0)
        {
            address = new Address { UserId = userId };
            _db.Addresses.Add(address);
        }
        else
        {
            var existing = all.FirstOrDefault(a => a.Id == model.Id);
            if (existing is null) return NotFound();
            address = existing;
        }

        address.RecipientName = model.RecipientName;
        address.Phone = model.Phone;
        address.Street = model.Street;
        address.City = model.City;
        address.Province = model.Province;
        address.PostalCode = model.PostalCode;
        address.IsDefault = model.IsDefault || all.Count == 0;

        if (address.IsDefault)
            foreach (var other in all.Where(a => a != address)) other.IsDefault = false;

        await _db.SaveChangesAsync();
        this.Success("Address saved.");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var address = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == User.UserId());
        if (address is null) return NotFound();
        _db.Addresses.Remove(address);
        await _db.SaveChangesAsync();
        this.Success("Address removed.");
        return RedirectToAction(nameof(Index));
    }
}
