# Setup, Docker, GitHub and Azure guide

## 1. Local setup (your computer)
1. Install .NET 10 SDK, Docker Desktop, Git.
2. `dotnet tool install --global dotnet-ef`
3. From the repo root:
   ```
   dotnet new sln -n VoltNest
   dotnet sln add VoltNest.Web VoltNest.Tests
   dotnet build
   ```
   Fix any compile errors (the code was written without a compiler available).
4. Create the first migration (REQUIRED – submit the generated `Migrations/` folder):
   ```
   dotnet ef migrations add InitialCreate --project VoltNest.Web
   ```
5. Run tests: `dotnet test`
6. Run locally with admin credentials via user-secrets (never commit them):
   ```
   cd VoltNest.Web
   dotnet user-secrets init
   dotnet user-secrets set "Admin:Email" "admin@voltnest.local"
   dotnet user-secrets set "Admin:Password" "Admin#12345"
   dotnet run
   ```

## 2. Docker
```
cp .env.example .env      # edit the passwords
docker compose up --build
```
Open http://localhost:8080. Take screenshots of `docker ps` and the running site.

## 3. GitHub (commit as you go!)
Create a repo, then use branches and many small commits, e.g.
`feature/auth`, `feature/products`, `feature/cart-checkout`, `feature/admin`, `feature/devops`.
Never commit `.env` or secrets (already in .gitignore).

## 4. CI/CD with GitHub Actions (Azure deployment is excluded for this course)
Your teacher excluded Azure; Docker and GitHub Actions are still required. `ci.yml` runs on every push:
1. **build-test** – checkout, install .NET 10, restore, build, run xUnit tests.
2. **docker** (main branch only) – builds the Docker image and publishes it to GitHub Container Registry (ghcr.io) – this is your "container registry" step.
3. **docker-smoke-test** – starts the app + SQL Server with Docker Compose in the pipeline, applies migrations and checks `/health` and the home page. This is your automated "deployment and availability" proof. (It needs your `Migrations/` folder committed.)

Screenshots to take: green workflow run, each job's log, the package under your repo's "Packages", `docker ps`, the running site.

Production note (for your report): with Azure available you would add a deploy job that applies an approved idempotent migration script (`dotnet ef migrations script --idempotent`) after taking a database backup, then deploys the image to App Service.
