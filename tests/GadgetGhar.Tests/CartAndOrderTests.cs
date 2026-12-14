using GadgetGhar.Web.Models;
using GadgetGhar.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Tests;

public class CartAndOrderTests
{
    private const string User = TestDatabase.UserId;

    private static async Task<int> PlaceAsync(TestDatabase t, int quantity)
    {
        await new CartService(t.Db).AddAsync(User, t.Product.Id, quantity);
        var result = await new OrderService(t.Db).PlaceOrderAsync(User, t.Address.Id);
        Assert.True(result.Succeeded, result.Error);
        return result.OrderId;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(6)]
    public async Task Cart_rejects_invalid_quantity(int quantity)
    {
        using var t = new TestDatabase(stock: 5);
        var result = await new CartService(t.Db).AddAsync(User, t.Product.Id, quantity);
        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Customer_cannot_change_another_customers_cart()
    {
        using var t = new TestDatabase();
        var cart = new CartService(t.Db);
        await cart.AddAsync(User, t.Product.Id, 1);
        var itemId = t.Db.CartItems.Single().Id;

        var result = await cart.UpdateQuantityAsync("someone-else", itemId, 2);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Placing_order_reduces_stock_clears_cart_and_creates_payment()
    {
        using var t = new TestDatabase(stock: 5, price: 1000m);
        var id = await PlaceAsync(t, 2);

        var order = t.Db.Orders.AsNoTracking().Include(o => o.Payment).Include(o => o.Items).Single(o => o.Id == id);
        Assert.Equal(3, t.CurrentStock());
        Assert.Empty(t.Db.CartItems.AsNoTracking());
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(2200m, order.Payment!.Amount);          // 2 x 1000 + 200 delivery
        Assert.Equal(PaymentStatus.Pending, order.Payment.Status);
        Assert.StartsWith("GG-", order.OrderNumber);
    }

    [Fact]
    public async Task Order_fails_when_stock_dropped_after_adding_to_cart()
    {
        using var t = new TestDatabase(stock: 5);
        await new CartService(t.Db).AddAsync(User, t.Product.Id, 4);
        t.Product.Stock = 1;
        await t.Db.SaveChangesAsync();

        var result = await new OrderService(t.Db).PlaceOrderAsync(User, t.Address.Id);

        Assert.False(result.Succeeded);
        Assert.Equal(1, t.CurrentStock());
        Assert.Empty(t.Db.Orders.AsNoTracking());
    }

    [Fact]
    public async Task Cancelling_restores_stock_only_once()
    {
        using var t = new TestDatabase(stock: 5);
        var id = await PlaceAsync(t, 2);
        var orders = new OrderService(t.Db);

        Assert.True((await orders.CancelByCustomerAsync(User, id)).Succeeded);
        Assert.False((await orders.CancelByCustomerAsync(User, id)).Succeeded);

        Assert.Equal(5, t.CurrentStock());
        Assert.Equal(PaymentStatus.Cancelled, t.Db.Payments.AsNoTracking().Single().Status);
    }

    [Fact]
    public async Task Delivering_marks_cash_payment_as_paid()
    {
        using var t = new TestDatabase();
        var id = await PlaceAsync(t, 1);
        var orders = new OrderService(t.Db);

        foreach (var status in new[] { OrderStatus.Confirmed, OrderStatus.Processing, OrderStatus.Shipped, OrderStatus.Delivered })
            Assert.True((await orders.ChangeStatusAsync(id, status)).Succeeded);

        Assert.Equal(PaymentStatus.Paid, t.Db.Payments.AsNoTracking().Single().Status);
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Confirmed)]
    public void Illegal_status_changes_are_not_allowed(OrderStatus from, OrderStatus to) =>
        Assert.DoesNotContain(to, OrderService.AllowedNext(from));

    [Fact]
    public async Task Database_rejects_negative_price()
    {
        using var t = new TestDatabase();
        t.Product.Price = -1m;
        await Assert.ThrowsAsync<DbUpdateException>(() => t.Db.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_rejects_product_with_unknown_category()
    {
        using var t = new TestDatabase();
        t.Db.Products.Add(new Product { Name = "X", Description = "X", Price = 10, CategoryId = 9999 });
        await Assert.ThrowsAsync<DbUpdateException>(() => t.Db.SaveChangesAsync());
    }
}
