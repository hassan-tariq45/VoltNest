using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.Services;

namespace VoltNest.Tests;

public class OrderServiceTests
{
    private static AppDbContext NewDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static async Task<(AppDbContext db, Product p)> Seed(int stock, int qty)
    {
        var db = NewDb();
        var cat = new Category { Name = "Test" };
        var p = new Product { Name = "Cable", Price = 100, Stock = stock, Category = cat };
        db.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1", FullName = "User One" });
        db.Addresses.Add(new Address { Id = 1, UserId = "u1", Line1 = "Street 1", City = "Lahore", Phone = "0300" });
        db.CartItems.Add(new CartItem { UserId = "u1", Product = p, Quantity = qty });
        await db.SaveChangesAsync();
        return (db, p);
    }

    [Fact]
    public async Task PlaceOrder_ReducesStock_ClearsCart_AndCalculatesTotal()
    {
        var (db, p) = await Seed(stock: 10, qty: 3);
        var r = await new OrderService(db).PlaceOrderAsync("u1", 1);
        Assert.True(r.Success);
        Assert.Equal(300m, r.Order!.TotalAmount);
        Assert.Equal(7, (await db.Products.FindAsync(p.Id))!.Stock);
        Assert.Empty(db.CartItems);
        Assert.Equal(PaymentStatus.Pending, r.Order.Payment!.Status);
    }

    [Fact]
    public async Task PlaceOrder_Fails_WhenStockInsufficient()
    {
        var (db, p) = await Seed(stock: 2, qty: 5);
        var r = await new OrderService(db).PlaceOrderAsync("u1", 1);
        Assert.False(r.Success);
        Assert.Equal(2, (await db.Products.FindAsync(p.Id))!.Stock);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task PlaceOrder_Fails_ForAnotherUsersAddress()
    {
        var (db, _) = await Seed(10, 1);
        var r = await new OrderService(db).PlaceOrderAsync("someone-else", 1);
        Assert.False(r.Success);
    }

    [Fact]
    public async Task CancelOrder_RestoresStock()
    {
        var (db, p) = await Seed(10, 4);
        var svc = new OrderService(db);
        var order = (await svc.PlaceOrderAsync("u1", 1)).Order!;
        Assert.True(await svc.UpdateStatusAsync(order.Id, OrderStatus.Cancelled));
        Assert.Equal(10, (await db.Products.FindAsync(p.Id))!.Stock);
    }

    [Fact]
    public async Task CancelledOrder_CannotChangeAgain()
    {
        var (db, _) = await Seed(10, 1);
        var svc = new OrderService(db);
        var order = (await svc.PlaceOrderAsync("u1", 1)).Order!;
        await svc.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);
        Assert.False(await svc.UpdateStatusAsync(order.Id, OrderStatus.Confirmed));
    }

    [Fact]
    public async Task Delivered_MarksPaymentPaid()
    {
        var (db, _) = await Seed(10, 1);
        var svc = new OrderService(db);
        var order = (await svc.PlaceOrderAsync("u1", 1)).Order!;
        await svc.UpdateStatusAsync(order.Id, OrderStatus.Delivered);
        Assert.Equal(PaymentStatus.Paid, (await db.Payments.FirstAsync()).Status);
    }
}
