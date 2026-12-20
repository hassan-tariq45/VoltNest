# VoltNest – Project Report (template; add your name, ID and screenshots)

## 1. Business idea
VoltNest sells electronics and mobile accessories (cases, chargers, audio, power banks) online with cash-on-delivery payment.

## 2. Architecture
- ASP.NET Core MVC 10, layered by responsibility: Models (entities), Data (DbContext, seeder), Services (OrderService – business rules), ViewModels, Controllers, Views. Admin features live in an MVC Area (`Areas/Admin`).
- Dependency injection: DbContext, Identity managers and `IOrderService` are injected into controllers.
- EF Core Code-First with migrations on SQL Server; Fluent API for indexes, one-to-one and delete behaviours.
- Authentication/authorization: ASP.NET Identity, hashed passwords, roles Admin/Customer, `[Authorize(Roles="Admin")]` on the admin area, ownership checks on customer data.
- Containerization: multi-stage Dockerfile + docker-compose (web + SQL Server), secrets through environment variables.
- CI/CD: GitHub Actions – restore, build, test, build/push Docker image to GHCR, then a Docker Compose smoke test that starts the app with SQL Server and checks /health. Azure deployment was excluded by the instructor.

## 3. Module mapping
| Module | Where |
|---|---|
| 1 Auth | AccountController, Login/Register views, Identity |
| 2 Profile | AccountController Profile, ChangePassword, Addresses |
| 3 Product mgmt | Areas/Admin ProductsController |
| 4 Category mgmt | Areas/Admin CategoriesController |
| 5 Browse/search | ProductsController Index/Details |
| 6 Cart | CartController |
| 7 Orders | OrdersController, Admin OrdersController, OrderService |
| 8 Checkout/Payment | CheckoutController, Payment entity (COD) |
| 9 Dashboard | Admin DashboardController |
| 10 Inventory | OrderService (reduce/restore stock, rowversion) |
| 11 Reviews | ReviewsController, Admin ReviewsController |
| 12 Reports | Admin ReportsController, Orders history |

## 4. Add here
ER diagram, screenshots (GitHub Actions, Docker containers, running app), testing report, challenges and limitations (image storage, COD only).
