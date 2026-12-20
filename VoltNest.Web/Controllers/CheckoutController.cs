using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.Services;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Controllers;

[Authorize]
public class CheckoutController(AppDbContext db, UserManager<ApplicationUser> um, IOrderService orders) : Controller
{
    public async Task<IActionResult> Index()
    {
        var uid = um.GetUserId(User)!;
        var items = await db.CartItems.Include(c => c.Product).Where(c => c.UserId == uid).ToListAsync();
        if (items.Count == 0) { TempData["Err"] = "Your cart is empty."; return RedirectToAction("Index", "Cart"); }
        var addresses = await db.Addresses.Where(a => a.UserId == uid).OrderByDescending(a => a.IsDefault).ToListAsync();
        if (addresses.Count == 0) { TempData["Err"] = "Add a delivery address first."; return RedirectToAction("AddAddress", "Account"); }
        return View(new CheckoutVM { Items = items, Addresses = addresses, AddressId = addresses[0].Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Place(int addressId)
    {
        var result = await orders.PlaceOrderAsync(um.GetUserId(User)!, addressId);
        if (!result.Success) { TempData["Err"] = result.Error; return RedirectToAction("Index", "Cart"); }
        TempData["Msg"] = $"Order {result.Order!.OrderNumber} placed. Pay cash on delivery.";
        return RedirectToAction("Details", "Orders", new { id = result.Order.Id });
    }
}
