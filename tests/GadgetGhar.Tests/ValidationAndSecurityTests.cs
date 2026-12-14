using System.ComponentModel.DataAnnotations;
using GadgetGhar.Web.Areas.Admin.Controllers;
using GadgetGhar.Web.Controllers;
using GadgetGhar.Web.Data;
using GadgetGhar.Web.Services;
using GadgetGhar.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace GadgetGhar.Tests;

public class ValidationAndSecurityTests
{
    private static bool IsValid(object model) =>
        Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), validateAllProperties: true);

    [Fact]
    public void Empty_registration_form_is_invalid() => Assert.False(IsValid(new RegisterViewModel()));

    [Fact]
    public void Invalid_email_is_rejected() => Assert.False(IsValid(new LoginViewModel { Email = "not-an-email", Password = "x" }));

    [Theory]
    [InlineData(-5, false)]
    [InlineData(0, false)]
    [InlineData(500, true)]
    public void Product_price_must_be_positive(int price, bool expected)
    {
        var model = new ProductFormViewModel { Name = "A", Description = "B", Price = price, Stock = 1, CategoryId = 1 };
        Assert.Equal(expected, IsValid(model));
    }

    [Theory]
    [InlineData(typeof(AdminController), Roles.Admin)]
    [InlineData(typeof(CartController), Roles.Customer)]
    [InlineData(typeof(CheckoutController), Roles.Customer)]
    [InlineData(typeof(GadgetGhar.Web.Controllers.OrdersController), Roles.Customer)]
    public void Controller_is_restricted_to_role(Type controller, string role)
    {
        var attribute = (AuthorizeAttribute?)Attribute.GetCustomAttribute(controller, typeof(AuthorizeAttribute));
        Assert.Equal(role, attribute?.Roles);
    }

    [Fact]
    public void Every_admin_controller_inherits_the_protected_base()
    {
        var unprotected = typeof(AdminController).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(AdminController).Namespace && t.Name.EndsWith("Controller"))
            .Where(t => !typeof(AdminController).IsAssignableFrom(t));
        Assert.Empty(unprotected);
    }

    [Fact]
    public void Upload_is_checked_by_content_not_file_name() =>
        Assert.Null(ImageStorage.DetectExtension("<script>alert(1)</script>"u8.ToArray()));
}
