using GadgetGhar.Web.Data;
using GadgetGhar.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Services;

public interface ICartService
{
    Task<Cart> GetCartAsync(string userId);
    Task<ServiceResult> AddAsync(string userId, int productId, int quantity);
    Task<ServiceResult> UpdateQuantityAsync(string userId, int itemId, int quantity);
    Task RemoveAsync(string userId, int itemId);
}

public class CartService : ICartService
{
    private readonly ApplicationDbContext _db;
    public CartService(ApplicationDbContext db) => _db = db;

    public async Task<Cart> GetCartAsync(string userId)
    {
        var cart = await _db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is not null) return cart;

        cart = new Cart { UserId = userId };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();
        return cart;
    }

    public async Task<ServiceResult> AddAsync(string userId, int productId, int quantity)
    {
        if (quantity < 1) return ServiceResult.Fail("Quantity must be at least 1.");

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        if (product is null) return ServiceResult.Fail("This product is not available.");

        var cart = await GetCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        var newQuantity = (long)(item?.Quantity ?? 0) + quantity;

        if (newQuantity > product.Stock)
            return ServiceResult.Fail($"Only {product.Stock} unit(s) of {product.Name} are in stock.");

        if (item is null)
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        else
            item.Quantity = (int)newQuantity;

        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateQuantityAsync(string userId, int itemId, int quantity)
    {
        if (quantity < 1) return ServiceResult.Fail("Quantity must be at least 1.");

        // Filtering by the cart owner stops one customer from editing another customer's cart.
        var item = await _db.CartItems.Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Cart!.UserId == userId);
        if (item is null) return ServiceResult.Fail("Cart item not found.");

        if (quantity > item.Product!.Stock)
            return ServiceResult.Fail($"Only {item.Product.Stock} unit(s) of {item.Product.Name} are in stock.");

        item.Quantity = quantity;
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task RemoveAsync(string userId, int itemId)
    {
        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.Id == itemId && i.Cart!.UserId == userId);
        if (item is null) return;
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
    }
}
