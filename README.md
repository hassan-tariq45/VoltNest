# VoltNest - Electronics & Mobile Accessories Store
ASP.NET Core MVC 10 · EF Core Code-First · SQL Server · Docker · GitHub Actions CI/CD

Customers browse, search, add to cart, check out (Cash on Delivery), track orders and review products.
Admins manage products, categories, orders, customers, reviews and view reports.

## Quick start
See [docs/Deployment-Guide.md](docs/Deployment-Guide.md) for local setup, migrations, Docker and GitHub Actions.

```
cp .env.example .env
docker compose up --build   # http://localhost:8080
```

## Docs
- [ER diagram](docs/ER-Diagram.md) · [Testing report](docs/Testing-Report.md) · [Project report](docs/Project-Report.md) · [Code walkthrough](docs/Code-Walkthrough.md)

Secrets are never committed: use user-secrets, environment variables and GitHub/Azure secrets.
