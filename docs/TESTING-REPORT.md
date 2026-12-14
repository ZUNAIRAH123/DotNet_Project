# Testing report

Fill **Actual result** and **Pass/Fail** after running each case yourself, and add screenshots. Automated tests: run `dotnet test` and paste the summary here.

| Field | Value |
|---|---|
| Tester |  |
| Date |  |
| Environment (local / Docker / Azure) |  |
| `dotnet test` summary |  |

| ID | Type | Test case | Expected result | Actual result | Pass/Fail |
|---|---|---|---|---|---|
| T01 | Functional | Register with valid data | Account created and signed in |  |  |
| T02 | Functional | Login as customer, then as admin | Home page; admin dashboard |  |  |
| T03 | Functional | Admin adds and edits a product with image | Change visible in shop |  |  |
| T04 | Functional | Search "cable", filter by category, sort by price | Correct products in correct order |  |  |
| T05 | Functional | Add, update and remove cart items | Totals recalculated |  |  |
| T06 | Functional | Place an order with Cash on Delivery | Order number shown, stock reduced |  |  |
| T07 | Functional | Admin moves order to Delivered | Payment becomes Paid |  |  |
| T08 | Functional | Customer cancels a pending order | Status Cancelled, stock restored |  |  |
| T09 | Functional | Review a delivered product, admin hides it | Review shown, then hidden |  |  |
| T10 | Validation | Submit empty registration form | Error messages, nothing saved |  |  |
| T11 | Validation | Enter invalid email | Email error |  |  |
| T12 | Validation | Quantity 0, -1 or above stock | Rejected with message |  |  |
| T13 | Validation | Negative product price | Rejected with message |  |  |
| T14 | Validation | Wrong password | "Invalid email or password" |  |  |
| T15 | Validation | Upload a .txt file renamed to .jpg | Upload rejected |  |  |
| T16 | Security | Open /Admin while logged out | Redirect to login |  |  |
| T17 | Security | Customer opens /Admin | Access denied |  |  |
| T18 | Security | Customer opens another customer's /Orders/Details/{id} | Page not found |  |  |
| T19 | Security | Five wrong passwords | Account locked |  |  |
| T20 | Security | Check AspNetUsers table | Only password hashes |  |  |
| T21 | Security | Search repository for passwords | None found |  |  |
| T22 | Database | Apply migrations to an empty database | All tables created |  |  |
| T23 | Database | Delete a category that has products | Blocked with message |  |  |
| T24 | Deployment | Open the Azure URL and /health | Site loads, "Healthy" |  |  |
| T25 | Deployment | Register and order on Azure | Order saved in Azure SQL |  |  |
| T26 | Deployment | Check Log stream | No unhandled errors |  |  |

## Screenshots to attach
- [ ] GitHub Actions successful run and test results
- [ ] `docker compose ps` / Docker Desktop containers
- [ ] Live Azure site (home, checkout, admin dashboard)
