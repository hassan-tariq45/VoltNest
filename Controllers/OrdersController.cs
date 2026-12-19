using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.Services;

namespace VoltNest.Web.Controllers;

[Authorize]
public class OrdersController(AppDbContext db, UserManager<ApplicationUser> um, IOrderService orders) : Controller
{
    public async Task<IActionResult> Index()
    {
        var uid = um.GetUserId(User)!;
        return View(await db.Orders.Where(o => o.UserId == uid).OrderByDescending(o => o.PlacedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var uid = um.GetUserId(User)!;
        var o = await db.Orders.Include(x => x.Items).ThenInclude(i => i.Product).Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        return o == null ? NotFound() : View(o);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var uid = um.GetUserId(User)!;
        var o = await db.Orders.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (o == null) return NotFound();
        if (o.Status is OrderStatus.Pending or OrderStatus.Confirmed)
            TempData[await orders.UpdateStatusAsync(id, OrderStatus.Cancelled) ? "Msg" : "Err"] = "Order cancellation processed.";
        else TempData["Err"] = "This order can no longer be cancelled.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
