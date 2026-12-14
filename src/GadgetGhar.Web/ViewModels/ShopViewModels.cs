using System.ComponentModel.DataAnnotations;
using GadgetGhar.Web.Models;

namespace GadgetGhar.Web.ViewModels;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public bool CanReview { get; set; }
    public ReviewViewModel NewReview { get; set; } = new();
}

public class ReviewViewModel
{
    public int ProductId { get; set; }
    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5.")] public int Rating { get; set; } = 5;
    [Required, StringLength(1000, MinimumLength = 5)] public string Comment { get; set; } = "";
}

public class CheckoutViewModel
{
    public Cart Cart { get; set; } = null!;
    public List<Address> Addresses { get; set; } = new();
    public int AddressId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total => Subtotal + DeliveryFee;
}
