using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class DashboardController(AppDbContext db, UserManager<ApplicationUser> um) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardVM
        {
            Customers = (await um.GetUsersInRoleAsync("Customer")).Count,
            Products = await db.Products.CountAsync(),
            Orders = await db.Orders.CountAsync(),
            Sales = await db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
            PendingOrders = await db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            Recent = await db.Orders.Include(o => o.User).OrderByDescending(o => o.PlacedAt).Take(8).ToListAsync()
        };
        return View(vm);
    }
}
