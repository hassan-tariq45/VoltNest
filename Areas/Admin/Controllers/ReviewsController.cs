using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ReviewsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Reviews.Include(r => r.Product).Include(r => r.User).OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var r = await db.Reviews.FindAsync(id);
        if (r != null) { r.IsApproved = !r.IsApproved; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.Reviews.FindAsync(id);
        if (r != null) { db.Reviews.Remove(r); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
