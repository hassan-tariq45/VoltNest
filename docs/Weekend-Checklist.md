# Weekend plan to Monday (do in order, tick as you go)

## Saturday
- [ ] Project opens, builds and runs (http://localhost:5080)
- [ ] Add the 20 product photos (see Product-Photo-Guide.md) - about 20 minutes
- [ ] Test every row of Testing-Report.md and take screenshots (register, add to cart, checkout, admin order status, review)
- [ ] Create GitHub repo VoltNest and push (Git menu in Visual Studio)

## Sunday
- [ ] Install Docker Desktop, run `docker compose up --build`, open http://localhost:8080, screenshot `docker ps` and the site
- [ ] Check the green GitHub Actions run (Actions tab), screenshot every job
- [ ] Fill Project-Report.md (name, ID, screenshots, ER diagram from ER-Diagram.md)
- [ ] Read Code-Walkthrough.md twice

## Viva - be able to answer
1. What is MVC? Show a Model, a View and a Controller from your project.
2. What is Code-First and what is a migration? (Migrations folder)
3. How are passwords stored? (hashed by ASP.NET Identity, never plain text)
4. How do Admin and Customer roles work? ([Authorize(Roles="Admin")], Areas/Admin)
5. What happens when an order is placed? (OrderService.PlaceOrderAsync: checks stock, reduces stock, clears cart)
6. What does the Dockerfile do? What does docker-compose.yml do?
7. What does the GitHub Actions pipeline do? (ci.yml: build, test, Docker image, compose smoke test)
8. Why is Azure not included? (instructor excluded it)
