# VoltNest – Testing Report
Automated: `dotnet test` (xUnit, EF Core InMemory) – 6 tests in `OrderServiceTests`: stock reduction, cart cleared, total calculation, insufficient stock rejected, foreign address rejected, cancel restores stock, final states locked, delivered marks payment paid.

Manual test cases – fill in Actual/Pass columns while you test and attach screenshots.

| ID | Area | Steps | Expected | Actual | Pass |
|----|------|-------|----------|--------|------|
| F1 | Functional | Register a new customer | Account created, logged in | | |
| F2 | Functional | Logout, then login | Login succeeds | | |
| F3 | Functional | Admin creates product with image | Appears in shop | | |
| F4 | Functional | Admin edits price/stock | Changes shown | | |
| F5 | Functional | Search "charger" | Only matching products | | |
| F6 | Functional | Filter by category / sort by price | Correct list/order | | |
| F7 | Functional | Add to cart, change qty, remove | Totals update | | |
| F8 | Functional | Checkout with COD | Order created, unique number, stock reduced | | |
| F9 | Functional | Admin sets order Shipped → Delivered | Status updates, payment Paid | | |
| F10 | Functional | Cancel Pending order | Status Cancelled, stock restored | | |
| F11 | Functional | Review a purchased product | Review shown; admin can hide | | |
| V1 | Validation | Submit empty register form | Field errors shown | | |
| V2 | Validation | Email "abc" | Invalid email error | | |
| V3 | Validation | Cart quantity 0 / more than stock | Removed / capped to stock | | |
| V4 | Validation | Product price -5 or 0 | Rejected | | |
| V5 | Validation | Wrong password | "Invalid email or password" | | |
| V6 | Validation | Upload .exe as product image | Rejected | | |
| S1 | Security | Open /Admin as anonymous | Redirect to login | | |
| S2 | Security | Open /Admin as customer | Access denied | | |
| S3 | Security | Customer opens another user's /Orders/Details/ID | 404 | | |
| S4 | Security | Check AspNetUsers.PasswordHash | Hashed, not plain text | | |
| S5 | Security | Search repo for secrets | None committed | | |
| D1 | Database | Delete category with products | Blocked with message | | |
| D2 | Database | Delete product that has orders | Archived, not deleted | | |
| D3 | Database | `dotnet ef database update` on empty DB | Succeeds | | |
| D4 | Database | App connects in Docker | Works | | |
| P1 | Deployment | Run `docker compose up` and open http://localhost:8080/health | "Healthy" | | |
| P2 | Deployment | Run F1–F9 against the Docker container | Pass | | |
| P3 | Deployment | Check `docker compose logs web` | No errors | | |
| P4 | CI/CD | Push to main, open GitHub Actions | build-test, docker and docker-smoke-test all green | | |
