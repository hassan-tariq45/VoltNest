# VoltNest – Database Design (ER diagram)
Paste the block into https://mermaid.live to export an image for your report.

```mermaid
erDiagram
    ApplicationUser ||--o{ Address : has
    ApplicationUser ||--o{ CartItem : has
    ApplicationUser ||--o{ Order : places
    ApplicationUser ||--o{ Review : writes
    Category ||--o{ Product : contains
    Product ||--o{ CartItem : "in"
    Product ||--o{ OrderItem : "sold as"
    Product ||--o{ Review : receives
    Order ||--|{ OrderItem : contains
    Order ||--|| Payment : "paid by"
    ApplicationUser { string Id PK  string FullName  string Email  string PhoneNumber  datetime CreatedAt }
    Address { int Id PK  string UserId FK  string Line1  string City  string Phone  bool IsDefault }
    Category { int Id PK  string Name  string Description }
    Product { int Id PK  int CategoryId FK  string Name  decimal Price  int Stock  string ImagePath  bool IsActive  byte RowVersion }
    CartItem { int Id PK  string UserId FK  int ProductId FK  int Quantity }
    Order { int Id PK  string OrderNumber UK  string UserId FK  datetime PlacedAt  int Status  decimal TotalAmount  string ShippingAddress }
    OrderItem { int Id PK  int OrderId FK  int ProductId FK  int Quantity  decimal UnitPrice }
    Payment { int Id PK  int OrderId FK  string Method  int Status  decimal Amount }
    Review { int Id PK  int ProductId FK  string UserId FK  int Rating  string Comment  bool IsApproved }
```
Roles (Admin, Customer) use the ASP.NET Identity tables AspNetRoles / AspNetUserRoles.

Key constraints: unique OrderNumber; unique (UserId, ProductId) on CartItem and on Review; Product→Category and OrderItem→Product use Restrict delete so order history is never lost; Product.RowVersion gives optimistic concurrency for stock; decimal(18,2) for all money.
