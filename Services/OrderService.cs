using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;

namespace VoltNest.Web.Services;

public record PlaceOrderResult(bool Success, string? Error, Order? Order);

public interface IOrderService
{
    Task<PlaceOrderResult> PlaceOrderAsync(string userId, int addressId);
    Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus);
}

public class OrderService(AppDbContext db) : IOrderService
{
    public async Task<PlaceOrderResult> PlaceOrderAsync(string userId, int addressId)
    {
        var addr = await db.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
        if (addr == null) return new(false, "Please select a valid delivery address.", null);

        var cart = await db.CartItems.Include(c => c.Product).Where(c => c.UserId == userId).ToListAsync();
        if (cart.Count == 0) return new(false, "Your cart is empty.", null);

        foreach (var c in cart)
        {
            if (c.Product == null || !c.Product.IsActive)
                return new(false, "A product in your cart is no longer available.", null);
            if (c.Product.Stock < c.Quantity)
                return new(false, $"Only {c.Product.Stock} of '{c.Product.Name}' left in stock.", null);
        }

        var total = cart.Sum(c => c.Product!.Price * c.Quantity);
        var order = new Order
        {
            OrderNumber = $"VN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            UserId = userId,
            TotalAmount = total,
            ShippingAddress = $"{addr.Line1}, {addr.City} {addr.PostalCode} | Phone: {addr.Phone}",
            Payment = new Payment { Method = "CashOnDelivery", Amount = total, Status = PaymentStatus.Pending },
            Items = cart.Select(c => new OrderItem { ProductId = c.ProductId, Quantity = c.Quantity, UnitPrice = c.Product!.Price }).ToList()
        };
        foreach (var c in cart) c.Product!.Stock -= c.Quantity;
        db.CartItems.RemoveRange(cart);
        db.Orders.Add(order);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Stock changed while ordering. Please review your cart and try again.", null);
        }
        return new(true, null, order);
    }

    public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null) return false;
        if (order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Delivered) return false; // final states
        if (newStatus == OrderStatus.Cancelled)
        {
            if (order.Status == OrderStatus.Shipped) return false; // cannot cancel once shipped
            foreach (var i in order.Items) if (i.Product != null) i.Product.Stock += i.Quantity;
        }
        order.Status = newStatus;
        if (newStatus == OrderStatus.Delivered && order.Payment != null) order.Payment.Status = PaymentStatus.Paid;
        await db.SaveChangesAsync();
        return true;
    }
}
