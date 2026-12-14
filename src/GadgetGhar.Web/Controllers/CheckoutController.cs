using GadgetGhar.Web.Data;
using GadgetGhar.Web.Infrastructure;
using GadgetGhar.Web.Services;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IOrderService _orders;
    private readonly ApplicationDbContext _db;

    public CheckoutController(ICartService cart, IOrderService orders, ApplicationDbContext db)
    {
        _cart = cart;
        _orders = orders;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var cart = await _cart.GetCartAsync(User.UserId());
        if (cart.Items.Count == 0) return RedirectToAction("Index", "Cart");

        // Validate stock before showing the checkout page.
        var problem = cart.Items.FirstOrDefault(i => !i.Product!.IsActive || i.Quantity > i.Product.Stock);
        if (problem is not null)
        {
            this.Error($"{problem.Product!.Name} is not available in the requested quantity.");
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await _db.Addresses.AsNoTracking().Where(a => a.UserId == User.UserId())
            .OrderByDescending(a => a.IsDefault).ToListAsync();
        var subtotal = cart.Items.Sum(i => i.Product!.Price * i.Quantity);

        return View(new CheckoutViewModel
        {
            Cart = cart,
            Addresses = addresses,
            AddressId = addresses.FirstOrDefault()?.Id ?? 0,
            Subtotal = subtotal,
            DeliveryFee = _orders.CalculateDeliveryFee(subtotal)
        });
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(int addressId)
    {
        var result = await _orders.PlaceOrderAsync(User.UserId(), addressId);
        if (!result.Succeeded)
        {
            this.Error(result.Error!);
            return RedirectToAction(nameof(Index));
        }
        this.Success("Order placed successfully.");
        return RedirectToAction("Details", "Orders", new { id = result.OrderId });
    }
}
