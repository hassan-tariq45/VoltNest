using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VoltNest.Web.Models;

namespace VoltNest.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp, IConfiguration config)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        // Production migrations are applied through the controlled CD process (see docs/Deployment-Guide.md).
        if (config.GetValue<bool>("Database:AutoMigrate")) await db.Database.MigrateAsync();

        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in new[] { "Admin", "Customer" })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        var email = config["Admin:Email"]; var pwd = config["Admin:Password"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(pwd))
        {
            var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
            if (await users.FindByEmailAsync(email) == null)
            {
                var admin = new ApplicationUser { UserName = email, Email = email, FullName = "Store Admin", EmailConfirmed = true };
                if ((await users.CreateAsync(admin, pwd)).Succeeded) await users.AddToRoleAsync(admin, "Admin");
            }
        }

        await SeedCatalogAsync(db);
    }

    // Seeds a 20-product catalog once. Product photos are picked up by file name:
    // put /wwwroot/images/products/<product-name-slug>.jpg and it shows automatically.
    private static async Task SeedCatalogAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync(p => p.Name == "Clear Crystal Case")) return; // catalog already loaded

        var catalog = new (string Category, string Name, string Description, decimal Price, int Stock)[]
        {
            ("Phone Cases", "Armor Shield Case", "Shock-absorbing rugged case with raised edges to protect the screen and camera.", 1499m, 40),
            ("Phone Cases", "Clear Crystal Case", "Slim transparent case that shows off your phone and resists yellowing.", 999m, 60),
            ("Phone Cases", "Leather Wallet Case", "Flip case with card slots and a magnetic closure.", 2499m, 25),
            ("Phone Cases", "MagSafe Silicone Case", "Soft-touch silicone case with a built-in magnet ring for wireless charging.", 1799m, 35),
            ("Chargers & Cables", "65W GaN Fast Charger", "Compact GaN charger that powers a phone and a laptop at the same time.", 4999m, 25),
            ("Chargers & Cables", "Braided USB-C Cable 2m", "Two-metre braided nylon cable for fast charging and data transfer.", 999m, 100),
            ("Chargers & Cables", "20W USB-C Wall Adapter", "Small fast-charging adapter suited for modern smartphones.", 1999m, 50),
            ("Chargers & Cables", "3-in-1 Wireless Charging Stand", "Charge your phone, earbuds and watch from a single stand.", 5999m, 15),
            ("Earbuds & Headphones", "AirBeat Wireless Earbuds", "Bluetooth earbuds with a charging case and long battery life.", 7999m, 30),
            ("Earbuds & Headphones", "BassPro Over-Ear Headphones", "Comfortable over-ear wireless headphones with deep bass.", 9999m, 18),
            ("Earbuds & Headphones", "Sport Neckband Earphones", "Sweat-resistant neckband earphones for workouts and running.", 2999m, 45),
            ("Earbuds & Headphones", "Wired Earphones with Mic", "Reliable wired earphones with an in-line microphone.", 799m, 120),
            ("Power Banks", "PowerMax 20000mAh", "Dual-port 20000mAh power bank that charges a phone several times.", 6499m, 20),
            ("Power Banks", "Slim 10000mAh Power Bank", "Pocket-sized power bank for everyday carry.", 3999m, 40),
            ("Power Banks", "30000mAh Laptop Power Bank", "High-capacity power bank with a USB-C output for laptops.", 11999m, 10),
            ("Smart Watches", "FitBand Pro Smart Band", "Fitness band with heart-rate, sleep and step tracking.", 5499m, 30),
            ("Smart Watches", "Active Smart Watch", "Large-display smartwatch with call and message notifications.", 8999m, 22),
            ("Smart Watches", "Kids GPS Smart Watch", "Kids watch with GPS location, calling and a durable strap.", 6999m, 16),
            ("Speakers & Stands", "Pocket Bluetooth Speaker", "Small portable speaker with clear sound and a splash-resistant body.", 3499m, 38),
            ("Speakers & Stands", "Adjustable Phone Stand", "Foldable aluminium stand with adjustable angle for desk use.", 1299m, 55)
        };

        var categories = await db.Categories.ToDictionaryAsync(c => c.Name);
        foreach (var name in catalog.Select(c => c.Category).Distinct())
            if (!categories.ContainsKey(name)) { var c = new Category { Name = name }; db.Categories.Add(c); categories[name] = c; }

        var existing = await db.Products.ToDictionaryAsync(p => p.Name);
        foreach (var item in catalog)
        {
            var image = $"/images/products/{Slug(item.Name)}.jpg";
            if (existing.TryGetValue(item.Name, out var p))
            {
                p.ImagePath ??= image;
                p.Description ??= item.Description;
            }
            else
            {
                db.Products.Add(new Product
                {
                    Name = item.Name, Description = item.Description, Price = item.Price, Stock = item.Stock,
                    Category = categories[item.Category], ImagePath = image
                });
            }
        }
        await db.SaveChangesAsync();
    }

    private static string Slug(string name) =>
        System.Text.RegularExpressions.Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
