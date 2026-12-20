# Code walkthrough – be ready to explain these in your demo
1. **Entities.cs** – each class is a table. Data annotations ([Required], [Range], [StringLength]) become both validation rules and DB constraints. `Product.RowVersion` ([Timestamp]) makes two customers buying the last item at once safe: the second save throws DbUpdateConcurrencyException.
2. **AppDbContext** – `IdentityDbContext<ApplicationUser>` adds the user/role tables. OnModelCreating adds unique indexes and `Restrict` deletes so order history survives product/category deletion.
3. **Program.cs** – registers EF, Identity (password rules, lockout), cookie paths, DI for IOrderService, and the area route + default route. Middleware order matters: static files → routing → authentication → authorization.
4. **DbSeeder** – creates roles, the admin (from env vars, never in code) and sample data. Migrations run on startup only when `Database:AutoMigrate` is true (local/Docker); production uses the approved SQL script.
5. **OrderService.PlaceOrderAsync** – checks address ownership, cart not empty, stock; builds Order + Items + Payment (price copied into OrderItem.UnitPrice so later price changes don't alter history); reduces stock; clears cart; one SaveChanges = atomic.
6. **UpdateStatusAsync** – state rules: Cancelled/Delivered final, no cancel after Shipped, cancel restores stock, Delivered marks COD payment Paid.
7. **Controllers** – thin: validate input, call EF/service, return view. `[ValidateAntiForgeryToken]` on every POST protects against CSRF; queries filter by the logged-in user id so customers can't see others' data.
8. **ViewModels** – shape the data per page and keep the DB entities from being over-posted.
9. **Docker/CI/CD** – Dockerfile builds in an SDK image, runs in a smaller ASP.NET image. compose links web to SQL Server using env vars. ci.yml = build+test → push image to GHCR → Docker Compose smoke test (app + SQL Server, checks /health).
