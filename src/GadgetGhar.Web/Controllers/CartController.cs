using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GadgetGhar.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class CartController : Controller
{
    private readonly ICartService _cart;
    public CartController(ICartService cart) => _cart = cart;

    public async Task<IActionResult> Index() => View(await _cart.GetCartAsync(User.UserId()));

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var result = await _cart.AddAsync(User.UserId(), productId, quantity);
        if (!result.Succeeded)
        {
            this.Error(result.Error!);
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        this.Success("Added to cart.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int itemId, int quantity)
    {
        var result = await _cart.UpdateQuantityAsync(User.UserId(), itemId, quantity);
        if (!result.Succeeded) this.Error(result.Error!);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int itemId)
    {
        await _cart.RemoveAsync(User.UserId(), itemId);
        return RedirectToAction(nameof(Index));
    }
}
