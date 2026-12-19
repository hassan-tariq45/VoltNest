using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;

namespace VoltNest.Web.Controllers;

[Authorize]
public class ReviewsController(AppDbContext db, UserManager<ApplicationUser> um) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int productId, int rating, string? comment)
    {
        var uid = um.GetUserId(User)!;
        var purchased = await db.OrderItems.AnyAsync(i => i.ProductId == productId && i.Order!.UserId == uid && i.Order.Status != OrderStatus.Cancelled);
        if (!purchased || rating < 1 || rating > 5 || (comment?.Length ?? 0) > 1000)
        {
            TempData["Err"] = "You can only review purchased products with a rating from 1 to 5.";
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        var existing = await db.Reviews.FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == uid);
        if (existing == null) db.Reviews.Add(new Review { ProductId = productId, UserId = uid, Rating = rating, Comment = comment });
        else { existing.Rating = rating; existing.Comment = comment; existing.CreatedAt = DateTime.UtcNow; }
        await db.SaveChangesAsync();
        TempData["Msg"] = "Thanks for your review.";
        return RedirectToAction("Details", "Products", new { id = productId });
    }
}
