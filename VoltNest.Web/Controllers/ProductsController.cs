using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Controllers;

public class ProductsController(AppDbContext db, UserManager<ApplicationUser> um) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, string? sort)
    {
        var q = db.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.Name.Contains(search));
        if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId);
        q = sort switch
        {
            "price_asc" => q.OrderBy(p => p.Price),
            "price_desc" => q.OrderByDescending(p => p.Price),
            _ => q.OrderBy(p => p.Name)
        };
        return View(new ProductListVM
        {
            Products = await q.ToListAsync(),
            Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync(),
            Search = search, CategoryId = categoryId, Sort = sort
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var p = await db.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (p == null) return NotFound();
        var reviews = await db.Reviews.Include(r => r.User).Where(r => r.ProductId == id && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
        var canReview = false;
        if (User.Identity?.IsAuthenticated == true)
        {
            var uid = um.GetUserId(User)!;
            canReview = await db.OrderItems.AnyAsync(i => i.ProductId == id && i.Order!.UserId == uid && i.Order.Status != OrderStatus.Cancelled);
        }
        return View(new ProductDetailsVM
        {
            Product = p, Reviews = reviews, CanReview = canReview,
            AverageRating = reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating)
        });
    }
}
