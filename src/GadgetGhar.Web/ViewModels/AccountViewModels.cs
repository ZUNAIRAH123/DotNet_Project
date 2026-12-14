using System.ComponentModel.DataAnnotations;

namespace GadgetGhar.Web.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required, RegularExpression(@"^(\+92|0)3\d{9}$", ErrorMessage = "Enter a mobile number like 03001234567.")]
    [Display(Name = "Mobile number")]
    public string PhoneNumber { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
}

public class ProfileViewModel
{
    public string Email { get; set; } = "";

    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, RegularExpression(@"^(\+92|0)3\d{9}$", ErrorMessage = "Enter a mobile number like 03001234567.")]
    [Display(Name = "Mobile number")]
    public string PhoneNumber { get; set; } = "";

    [StringLength(20), Phone, Display(Name = "Alternate phone")]
    public string? AlternatePhone { get; set; }
}

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8), Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}

public class AddressViewModel
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Recipient name")] public string RecipientName { get; set; } = "";
    [Required, StringLength(20), Phone] public string Phone { get; set; } = "";
    [Required, StringLength(200), Display(Name = "House / street")] public string Street { get; set; } = "";
    [Required, StringLength(60)] public string City { get; set; } = "";
    [Required, StringLength(60)] public string Province { get; set; } = "";
    [StringLength(10), Display(Name = "Postal code")] public string? PostalCode { get; set; }
    [Display(Name = "Use as default address")] public bool IsDefault { get; set; }
}
