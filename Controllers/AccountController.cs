using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Data;
using VoltNest.Web.Models;
using VoltNest.Web.ViewModels;

namespace VoltNest.Web.Controllers;

public class AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm, AppDbContext db) : Controller
{
    [HttpGet] public IActionResult Register() => View(new RegisterVM());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = new ApplicationUser { UserName = m.Email, Email = m.Email, FullName = m.FullName, PhoneNumber = m.PhoneNumber };
        var result = await um.CreateAsync(user, m.Password); // password is hashed by Identity (PBKDF2)
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(m);
        }
        await um.AddToRoleAsync(user, "Customer");
        await sm.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null, bool admin = false)
    {
        ViewBag.ReturnUrl = returnUrl; ViewBag.IsAdmin = admin;
        return View(new LoginVM());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM m, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(m);
        var r = await sm.PasswordSignInAsync(m.Email, m.Password, m.RememberMe, lockoutOnFailure: true);
        if (r.Succeeded)
        {
            var user = await um.FindByEmailAsync(m.Email);
            if (user != null && await um.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
        }
        ModelState.AddModelError("", r.IsLockedOut
            ? "Too many failed attempts. This account is locked for 5 minutes."
            : "Invalid email or password. The account locks for 5 minutes after 5 failed attempts.");
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await sm.SignOutAsync(); return RedirectToAction("Index", "Home"); }

    public IActionResult AccessDenied() => View();

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var u = await um.GetUserAsync(User);
        return View(new ProfileVM { FullName = u!.FullName, Email = u.Email!, PhoneNumber = u.PhoneNumber ?? "" });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileVM m)
    {
        var u = await um.GetUserAsync(User);
        m.Email = u!.Email!;
        if (!ModelState.IsValid) return View(m);
        u.FullName = m.FullName; u.PhoneNumber = m.PhoneNumber;
        await um.UpdateAsync(u);
        TempData["Msg"] = "Profile updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpGet] public IActionResult ChangePassword() => View(new ChangePasswordVM());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM m)
    {
        if (!ModelState.IsValid) return View(m);
        var u = await um.GetUserAsync(User);
        var r = await um.ChangePasswordAsync(u!, m.CurrentPassword, m.NewPassword);
        if (!r.Succeeded)
        {
            foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
            return View(m);
        }
        await sm.RefreshSignInAsync(u!);
        TempData["Msg"] = "Password changed.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    public async Task<IActionResult> Addresses()
    {
        var uid = um.GetUserId(User)!;
        return View(await db.Addresses.Where(a => a.UserId == uid).OrderByDescending(a => a.IsDefault).ToListAsync());
    }

    [Authorize, HttpGet] public IActionResult AddAddress() => View(new AddressVM());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(AddressVM m)
    {
        if (!ModelState.IsValid) return View(m);
        var uid = um.GetUserId(User)!;
        if (m.IsDefault)
            foreach (var a in await db.Addresses.Where(a => a.UserId == uid && a.IsDefault).ToListAsync()) a.IsDefault = false;
        db.Addresses.Add(new Address { UserId = uid, Line1 = m.Line1, City = m.City, PostalCode = m.PostalCode, Phone = m.Phone, IsDefault = m.IsDefault });
        await db.SaveChangesAsync();
        TempData["Msg"] = "Address saved.";
        return RedirectToAction(nameof(Addresses));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var uid = um.GetUserId(User)!;
        var a = await db.Addresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (a != null) { db.Addresses.Remove(a); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Addresses));
    }
}
