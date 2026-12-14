using System.Security.Cryptography;
using GadgetGhar.Web.Data;
using GadgetGhar.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Services;

public record PlaceOrderResult(bool Succeeded, int OrderId = 0, string? Error = null);

public interface IOrderService
{
    decimal CalculateDeliveryFee(decimal subtotal);
    Task<PlaceOrderResult> PlaceOrderAsync(string userId, int addressId);
    Task<ServiceResult> ChangeStatusAsync(int orderId, OrderStatus newStatus);
    Task<ServiceResult> CancelByCustomerAsync(string userId, int orderId);
}

public class OrderService : IOrderService
{
    public const decimal DeliveryCharge = 200m;
    public const decimal FreeDeliveryFrom = 5000m;

    private readonly ApplicationDbContext _db;
    public OrderService(ApplicationDbContext db) => _db = db;

    public decimal CalculateDeliveryFee(decimal subtotal) => subtotal >= FreeDeliveryFrom ? 0m : DeliveryCharge;

    /// <summary>Which statuses an order may move to from its current status.</summary>
    public static IReadOnlyList<OrderStatus> AllowedNext(OrderStatus current) => current switch
    {
        OrderStatus.Pending => new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
        OrderStatus.Confirmed => new[] { OrderStatus.Processing, OrderStatus.Cancelled },
        OrderStatus.Processing => new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
        OrderStatus.Shipped => new[] { OrderStatus.Delivered },
        _ => Array.Empty<OrderStatus>()
    };

    public async Task<PlaceOrderResult> PlaceOrderAsync(string userId, int addressId)
    {
        var address = await _db.Addresses.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
        if (address is null) return new(false, Error: "Please select a valid delivery address.");

        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null || cart.Items.Count == 0) return new(false, Error: "Your cart is empty.");

        // Stock reduction, order creation and cart clearing succeed or fail together.
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var order = new Order
        {
            OrderNumber = NewOrderNumber(),
            UserId = userId,
            ShipName = address.RecipientName,
            ShipPhone = address.Phone,
            ShipAddress = $"{address.Street}, {address.City}, {address.Province} {address.PostalCode}".Trim()
        };

        foreach (var item in cart.Items.OrderBy(i => i.ProductId))
        {
            var quantity = item.Quantity;
            // One conditional UPDATE: two customers cannot both buy the last unit.
            var updated = await _db.Products
                .Where(p => p.Id == item.ProductId && p.IsActive && p.Stock >= quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - quantity));

            if (updated == 0)
            {
                await transaction.RollbackAsync();
                return new(false, Error: $"Not enough stock for {item.Product!.Name}. Please update your cart.");
            }

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product!.Name,
                UnitPrice = item.Product.Price,
                Quantity = quantity
            });
        }

        var subtotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.DeliveryFee = CalculateDeliveryFee(subtotal);
        order.Payment = new Payment { Amount = subtotal + order.DeliveryFee };

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new(true, order.Id);
    }

    public async Task<ServiceResult> ChangeStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _db.Orders.AsNoTracking().Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null) return ServiceResult.Fail("Order not found.");

        var current = order.Status;
        if (!AllowedNext(current).Contains(newStatus))
            return ServiceResult.Fail($"An order cannot move from {current} to {newStatus}.");

        await using var transaction = await _db.Database.BeginTransactionAsync();

        // Only succeeds if nobody changed the status meanwhile, so stock is never restored twice.
        var changed = await _db.Orders
            .Where(o => o.Id == orderId && o.Status == current)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, newStatus));
        if (changed == 0) return ServiceResult.Fail("The order was just updated by someone else. Please reload.");

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
            {
                var quantity = item.Quantity;
                await _db.Products.Where(p => p.Id == item.ProductId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + quantity));
            }
            await _db.Payments.Where(p => p.OrderId == orderId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Status, PaymentStatus.Cancelled));
        }
        else if (newStatus == OrderStatus.Delivered)
        {
            // Cash on Delivery: money is collected when the parcel is handed over.
            var now = DateTime.UtcNow;
            await _db.Payments.Where(p => p.OrderId == orderId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Status, PaymentStatus.Paid)
                    .SetProperty(p => p.PaidAt, now));
        }

        await transaction.CommitAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CancelByCustomerAsync(string userId, int orderId)
    {
        var order = await _db.Orders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        if (order is null) return ServiceResult.Fail("Order not found.");

        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
            return ServiceResult.Fail("This order is already being processed and cannot be cancelled.");

        return await ChangeStatusAsync(orderId, OrderStatus.Cancelled);
    }

    private static string NewOrderNumber() =>
        $"GG-{DateTime.UtcNow:yyyyMMdd}-{Convert.ToHexString(RandomNumberGenerator.GetBytes(4))}";
}
