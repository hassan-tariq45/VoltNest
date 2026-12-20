using System.ComponentModel.DataAnnotations;
using VoltNest.Web.Models;

namespace VoltNest.Web.ViewModels;

public class RegisterVM
{
    [Required, StringLength(100), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, Phone, Display(Name = "Phone number")] public string PhoneNumber { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match."), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
public class LoginVM
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
}
public class ProfileVM
{
    [Required, StringLength(100), Display(Name = "Full name")] public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    [Required, Phone, Display(Name = "Phone number")] public string PhoneNumber { get; set; } = "";
}
public class ChangePasswordVM
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")] public string CurrentPassword { get; set; } = "";
    [Required, DataType(DataType.Password), Display(Name = "New password")] public string NewPassword { get; set; } = "";
    [DataType(DataType.Password), Compare("NewPassword", ErrorMessage = "Passwords do not match."), Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}
public class AddressVM
{
    [Required, StringLength(150), Display(Name = "Address")] public string Line1 { get; set; } = "";
    [Required, StringLength(80)] public string City { get; set; } = "";
    [StringLength(20), Display(Name = "Postal code")] public string? PostalCode { get; set; }
    [Required, Phone] public string Phone { get; set; } = "";
    [Display(Name = "Make default")] public bool IsDefault { get; set; }
}
public class ProductListVM
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Sort { get; set; }
}
public class ProductDetailsVM
{
    public Product Product { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public bool CanReview { get; set; }
}
public class CheckoutVM
{
    public List<CartItem> Items { get; set; } = new();
    public List<Address> Addresses { get; set; } = new();
    public int AddressId { get; set; }
    public decimal Total => Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
}
public class ProductFormVM
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [StringLength(2000)] public string? Description { get; set; }
    [Range(0.01, 10000000, ErrorMessage = "Price must be greater than zero.")] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
    [Display(Name = "Category")] public int CategoryId { get; set; }
    [Display(Name = "Active")] public bool IsActive { get; set; } = true;
    public string? ExistingImage { get; set; }
    [Display(Name = "Image")] public IFormFile? Image { get; set; }
}
public class DashboardVM
{
    public int Customers { get; set; }
    public int Products { get; set; }
    public int Orders { get; set; }
    public decimal Sales { get; set; }
    public int PendingOrders { get; set; }
    public List<Order> Recent { get; set; } = new();
}
public record StatusRow(string Status, int Orders, decimal Amount);
public record ProductSalesRow(string Name, int Units, decimal Revenue);
public record DailySalesRow(DateTime Day, int Orders, decimal Amount);
public class ReportsVM
{
    public List<StatusRow> ByStatus { get; set; } = new();
    public List<ProductSalesRow> ByProduct { get; set; } = new();
    public List<DailySalesRow> Daily { get; set; } = new();
}
