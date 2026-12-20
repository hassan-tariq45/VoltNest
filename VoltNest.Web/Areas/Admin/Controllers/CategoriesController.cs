using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class CategoriesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Categories.Include(c => c.Products).OrderBy(c => c.Name).ToListAsync());

    [HttpGet] public IActionResult Create() => View("Form", new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Category c)
    {
        if (!ModelState.IsValid) return View("Form", c);
        db.Categories.Add(c); await db.SaveChangesAsync();
        TempData["Msg"] = "Category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await db.Categories.FindAsync(id);
        return c == null ? NotFound() : View("Form", c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Description")] Category m)
    {
        var c = await db.Categories.FindAsync(id);
        if (c == null) return NotFound();
        if (!ModelState.IsValid) { m.Id = id; return View("Form", m); }
        c.Name = m.Name; c.Description = m.Description;
        await db.SaveChangesAsync();
        TempData["Msg"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c == null) return NotFound();
        if (await db.Products.AnyAsync(p => p.CategoryId == id)) { TempData["Err"] = "Cannot delete a category that still has products."; }
        else { db.Categories.Remove(c); await db.SaveChangesAsync(); TempData["Msg"] = "Category deleted."; }
        return RedirectToAction(nameof(Index));
    }
}
