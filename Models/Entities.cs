using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace VoltNest.Web.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Address
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(150)] public string Line1 { get; set; } = "";
    [Required, StringLength(80)] public string City { get; set; } = "";
    [StringLength(20)] public string? PostalCode { get; set; }
    [Required, Phone] public string Phone { get; set; } = "";
    public bool IsDefault { get; set; }
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [StringLength(300)] public string? Description { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [StringLength(2000)] public string? Description { get; set; }
    [Range(0.01, 10000000), Column(TypeName = "decimal(18,2)")] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; } = true;
    [Timestamp] public byte[]? RowVersion { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class CartItem
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Range(1, 100)] public int Quantity { get; set; } = 1;
}

public enum OrderStatus { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled }
public enum PaymentStatus { Pending, Paid, Refunded }

public class Order
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string OrderNumber { get; set; } = "";
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; }
    [Required, StringLength(400)] public string ShippingAddress { get; set; } = "";
    public Payment? Payment { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal UnitPrice { get; set; }
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    [StringLength(30)] public string Method { get; set; } = "CashOnDelivery";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    [Column(TypeName = "decimal(18,2)")] public decimal Amount { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    [StringLength(1000)] public string? Comment { get; set; }
    public bool IsApproved { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
