using System.ComponentModel.DataAnnotations;
using GadgetGhar.Web.Models;

namespace GadgetGhar.Web.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [Required, Range(typeof(decimal), "1", "10000000", ErrorMessage = "Price must be between 1 and 10,000,000.")]
    public decimal? Price { get; set; }
    [Required, Range(0, 100000, ErrorMessage = "Stock cannot be negative.")]
    public int? Stock { get; set; }
    [Required(ErrorMessage = "Select a category."), Display(Name = "Category")]
    public int? CategoryId { get; set; }
    [Display(Name = "Visible in store")] public bool IsActive { get; set; } = true;
    [Display(Name = "Product image (JPG, PNG, WEBP, max 2 MB)")] public IFormFile? Image { get; set; }
    public string? ExistingImagePath { get; set; }
    public List<Category> Categories { get; set; } = new();
}

public class CategoryFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
}

public class DashboardViewModel
{
    public int Customers { get; set; }
    public int Products { get; set; }
    public int Orders { get; set; }
    public int PendingOrders { get; set; }
    public decimal TotalSales { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
    public List<Product> LowStock { get; set; } = new();
}

public class CustomerRow
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public int OrderCount { get; set; }
    public bool IsBlocked { get; set; }
}

public record DailySales(DateTime Date, int Orders, decimal Amount);
public record ProductSales(string Product, int Quantity, decimal Amount);
public record StatusCount(OrderStatus Status, int Count);

public class SalesReportViewModel
{
    [DataType(DataType.Date)] public DateTime From { get; set; }
    [DataType(DataType.Date)] public DateTime To { get; set; }
    public List<DailySales> Daily { get; set; } = new();
    public List<ProductSales> ByProduct { get; set; } = new();
    public List<StatusCount> ByStatus { get; set; } = new();
}
