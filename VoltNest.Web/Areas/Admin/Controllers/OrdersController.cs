using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.Services;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class OrdersController(AppDbContext db, IOrderService orders) : Controller
{
    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var q = db.Orders.Include(o => o.User).AsQueryable();
        if (status.HasValue) q = q.Where(o => o.Status == status);
        ViewBag.Status = status;
        return View(await q.OrderByDescending(o => o.PlacedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var o = await db.Orders.Include(x => x.User).Include(x => x.Payment)
            .Include(x => x.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(x => x.Id == id);
        return o == null ? NotFound() : View(o);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var ok = await orders.UpdateStatusAsync(id, status);
        TempData[ok ? "Msg" : "Err"] = ok ? "Order status updated." : "This status change is not allowed (final or shipped order).";
        return RedirectToAction(nameof(Details), new { id });
    }
}
