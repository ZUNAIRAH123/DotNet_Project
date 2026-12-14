using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GadgetGhar.Web.Models;

/// <summary>Login account. Email, password hash, phone and lockout come from IdentityUser.</summary>
public class ApplicationUser : IdentityUser
{
    public CustomerProfile? Profile { get; set; }
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class CustomerProfile
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [StringLength(20)] public string? AlternatePhone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Address
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(100)] public string RecipientName { get; set; } = "";
    [Required, StringLength(20)] public string Phone { get; set; } = "";
    [Required, StringLength(200)] public string Street { get; set; } = "";
    [Required, StringLength(60)] public string City { get; set; } = "";
    [Required, StringLength(60)] public string Province { get; set; } = "";
    [StringLength(10)] public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    [StringLength(260)] public string? ImagePath { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class Cart
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public Cart? Cart { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
}

public enum OrderStatus { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled }
public enum PaymentMethod { CashOnDelivery }
public enum PaymentStatus { Pending, Paid, Cancelled }

public class Order
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string OrderNumber { get; set; } = "";
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal DeliveryFee { get; set; }

    // Address is copied on purpose: editing or deleting a saved address must not change old orders.
    [Required, StringLength(100)] public string ShipName { get; set; } = "";
    [Required, StringLength(20)] public string ShipPhone { get; set; } = "";
    [Required, StringLength(400)] public string ShipAddress { get; set; } = "";

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    // Name and price at the time of purchase.
    [Required, StringLength(120)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public PaymentMethod Method { get; set; } = PaymentMethod.CashOnDelivery;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public DateTime? PaidAt { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public int Rating { get; set; }
    [Required, StringLength(1000)] public string Comment { get; set; } = "";
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
