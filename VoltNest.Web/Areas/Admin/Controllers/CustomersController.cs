using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class CustomersController(AppDbContext db, UserManager<ApplicationUser> um) : Controller
{
    public async Task<IActionResult> Index()
    {
        var customers = (await um.GetUsersInRoleAsync("Customer")).OrderBy(u => u.FullName).ToList();
        ViewBag.OrderCounts = await db.Orders.GroupBy(o => o.UserId).ToDictionaryAsync(g => g.Key, g => g.Count());
        return View(customers);
    }
}
