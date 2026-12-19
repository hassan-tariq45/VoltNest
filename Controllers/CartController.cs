using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;

namespace VoltNest.Web.Controllers;

[Authorize]
public class CartController(AppDbContext db, UserManager<ApplicationUser> um) : Controller
{
    public async Task<IActionResult> Index()
    {
        var uid = um.GetUserId(User)!;
        return View(await db.CartItems.Include(c => c.Product).Where(c => c.UserId == uid).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var uid = um.GetUserId(User)!;
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == productId && x.IsActive);
        if (p == null || quantity < 1) return BadRequest();
        if (p.Stock <= 0) { TempData["Err"] = "Out of stock."; return RedirectToAction("Details", "Products", new { id = productId }); }

        var item = await db.CartItems.FirstOrDefaultAsync(c => c.UserId == uid && c.ProductId == productId);
        var newQty = Math.Min((item?.Quantity ?? 0) + quantity, p.Stock);
        if (item == null) db.CartItems.Add(new CartItem { UserId = uid, ProductId = productId, Quantity = newQty });
        else item.Quantity = newQty;
        await db.SaveChangesAsync();
        TempData["Msg"] = $"'{p.Name}' added to cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        var uid = um.GetUserId(User)!;
        var item = await db.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == id && c.UserId == uid);
        if (item == null) return NotFound();
        if (quantity < 1) db.CartItems.Remove(item);
        else
        {
            if (quantity > item.Product!.Stock) { quantity = item.Product.Stock; TempData["Err"] = $"Only {quantity} available."; }
            item.Quantity = quantity;
        }
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var uid = um.GetUserId(User)!;
        var item = await db.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == uid);
        if (item != null) { db.CartItems.Remove(item); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
