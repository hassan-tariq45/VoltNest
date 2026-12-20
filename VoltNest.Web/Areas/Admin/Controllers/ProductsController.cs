using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ProductsController(AppDbContext db, IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExt = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<IActionResult> Index() =>
        View(await db.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync());

    private async Task LoadCategories(int? selected = null) =>
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", selected);

    [HttpGet] public async Task<IActionResult> Create() { await LoadCategories(); return View("Form", new ProductFormVM()); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormVM m)
    {
        var imgError = ValidateImage(m.Image);
        if (imgError != null) ModelState.AddModelError(nameof(m.Image), imgError);
        if (!ModelState.IsValid) { await LoadCategories(m.CategoryId); return View("Form", m); }
        db.Products.Add(new Product
        {
            Name = m.Name, Description = m.Description, Price = m.Price, Stock = m.Stock,
            CategoryId = m.CategoryId, IsActive = m.IsActive, ImagePath = await SaveImage(m.Image)
        });
        await db.SaveChangesAsync();
        TempData["Msg"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p == null) return NotFound();
        await LoadCategories(p.CategoryId);
        return View("Form", new ProductFormVM
        {
            Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, Stock = p.Stock,
            CategoryId = p.CategoryId, IsActive = p.IsActive, ExistingImage = p.ImagePath
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormVM m)
    {
        var p = await db.Products.FindAsync(id);
        if (p == null) return NotFound();
        var imgError = ValidateImage(m.Image);
        if (imgError != null) ModelState.AddModelError(nameof(m.Image), imgError);
        if (!ModelState.IsValid) { m.ExistingImage = p.ImagePath; await LoadCategories(m.CategoryId); return View("Form", m); }
        p.Name = m.Name; p.Description = m.Description; p.Price = m.Price; p.Stock = m.Stock;
        p.CategoryId = m.CategoryId; p.IsActive = m.IsActive;
        if (m.Image != null) p.ImagePath = await SaveImage(m.Image);
        await db.SaveChangesAsync();
        TempData["Msg"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p == null) return NotFound();
        if (await db.OrderItems.AnyAsync(i => i.ProductId == id))
        {   // keep order history intact: archive instead of deleting
            p.IsActive = false;
            TempData["Msg"] = "Product has orders, so it was archived (hidden) instead of deleted.";
        }
        else
        {
            db.CartItems.RemoveRange(db.CartItems.Where(c => c.ProductId == id));
            db.Reviews.RemoveRange(db.Reviews.Where(r => r.ProductId == id));
            db.Products.Remove(p);
            TempData["Msg"] = "Product deleted.";
        }
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static string? ValidateImage(IFormFile? f)
    {
        if (f == null || f.Length == 0) return null;
        if (!AllowedExt.Contains(Path.GetExtension(f.FileName).ToLowerInvariant())) return "Only JPG, PNG or WEBP images are allowed.";
        if (f.Length > 2 * 1024 * 1024) return "Image must be 2 MB or smaller.";
        return null;
    }

    private async Task<string?> SaveImage(IFormFile? f)
    {
        if (f == null || f.Length == 0) return null;
        var dir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLowerInvariant();
        await using var fs = System.IO.File.Create(Path.Combine(dir, name));
        await f.CopyToAsync(fs);
        return "/uploads/" + name;
    }
}
