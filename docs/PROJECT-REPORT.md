# Project report: GadgetGhar

## 1. Business scenario
GadgetGhar is a small online shop selling mobile accessories (audio, charging, protection) in Pakistan. Customers pay cash on delivery. Orders above Rs. 5,000 are delivered free, otherwise Rs. 200. The shop owner manages stock, orders, reviews and reports from an admin panel.

## 2. Architecture
| Layer | Location | Responsibility |
|---|---|---|
| Views | `Views`, `Areas/Admin/Views` | Razor pages with Bootstrap |
| Controllers | `Controllers`, `Areas/Admin/Controllers` | Handle requests, check authorization |
| ViewModels | `ViewModels` | Form input and validation rules |
| Services | `Services` | Cart, order, inventory and image rules |
| Data | `Data`, `Models` | EF Core context, entities, seeding |

Services are registered with dependency injection and controllers receive them through constructors.

## 3. Database
See `er-diagram.png`. Main decisions:
- Identity tables hold users and roles. `CustomerProfile` holds only what Identity does not.
- `OrderItem` keeps product name and price, and `Order` keeps the address text, so history does not change when a product or address is edited.
- Order total is stored once, in `Payment.Amount`.
- Constraints: unique category name, order number, cart per user, product per cart, review per user per product; check constraints on price, stock, quantity and rating.
- Deleting a category with products is blocked. A product that has orders is hidden, not deleted.

## 4. Key workflows
**Checkout:** validate address and cart, start a transaction, reduce each product's stock with a conditional update (`WHERE Stock >= quantity`), create order, items and payment, empty the cart, commit. Any shortage rolls everything back.

**Order status:** Pending -> Confirmed -> Processing -> Shipped -> Delivered. Cancellation is allowed before shipping and returns stock. Delivery marks the cash payment as Paid.

**Reviews:** only for a product in the customer's delivered order, once.

## 5. Security
- Passwords hashed by ASP.NET Core Identity; lockout after 5 failed attempts.
- Role-based `[Authorize]`; every record lookup is filtered by the signed-in user.
- Anti-forgery token on all POST requests; Razor output encoding.
- EF Core parameterised queries.
- Uploads checked by file content and limited to 2 MB.
- Secrets come from user secrets, `.env` or Azure settings, never from the repository.

## 6. DevOps
Multi-stage Dockerfile running as a non-root user; Docker Compose with SQL Server and persistent volumes; GitHub Actions for build, test, image, registry and approved deployment (see `DEPLOYMENT.md`).

## 7. Limitations and future work
No online payment gateway, email confirmation or password reset by email. Images are stored on disk; Azure Blob Storage would suit multiple server instances. Reports are calculated in memory, which is fine for a small shop.
