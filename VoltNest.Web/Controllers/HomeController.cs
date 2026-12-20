using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(new HomeVM
        {
            Categories = await db.Categories.Include(c => c.Products).OrderBy(c => c.Name).ToListAsync(),
            NewArrivals = await db.Products.Include(p => p.Category)
                .Where(p => p.IsActive && p.Stock > 0).OrderByDescending(p => p.Id).Take(8).ToListAsync()
        });
    }
    public IActionResult Error() => View();
}
