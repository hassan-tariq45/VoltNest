using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ReportsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var byStatus = (await db.Orders.GroupBy(o => o.Status)
            .Select(g => new { g.Key, Count = g.Count(), Amount = g.Sum(o => o.TotalAmount) }).ToListAsync())
            .Select(x => new StatusRow(x.Key.ToString(), x.Count, x.Amount)).ToList();

        var byProduct = await db.OrderItems.Where(i => i.Order!.Status != OrderStatus.Cancelled)
            .GroupBy(i => i.Product!.Name)
            .Select(g => new ProductSalesRow(g.Key, g.Sum(i => i.Quantity), g.Sum(i => i.Quantity * i.UnitPrice)))
            .OrderByDescending(r => r.Revenue).ToListAsync();

        var since = DateTime.UtcNow.Date.AddDays(-29);
        var daily = await db.Orders.Where(o => o.Status != OrderStatus.Cancelled && o.PlacedAt >= since)
            .GroupBy(o => o.PlacedAt.Date)
            .Select(g => new DailySalesRow(g.Key, g.Count(), g.Sum(o => o.TotalAmount)))
            .OrderByDescending(r => r.Day).ToListAsync();

        return View(new ReportsVM { ByStatus = byStatus, ByProduct = byProduct, Daily = daily });
    }
}
