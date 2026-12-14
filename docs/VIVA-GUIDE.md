# Viva ki tayyari (Roman Urdu)

| Sawal | Jawab | Code kahan hai |
|---|---|---|
| MVC kya hai, yahan kaise use hua? | Model data hai, View screen, Controller request sambhalta hai. Business rules Services mein hain. | `Controllers`, `Views`, `Services` |
| Code-First / migration kya hai? | Pehle C# classes banti hain, migration un se database ka schema banati/badalti hai. | `Models`, `Data/Migrations` |
| Relationships kahan define hain? | Fluent API se. | `Data/ApplicationDbContext.cs` |
| Password kaise save hota hai? | Identity salted hash save karta hai, plain text nahi. | `AccountController.Register` |
| Authentication aur authorization mein farq? | Pehla: user kaun hai (cookie login). Doosra: kya kar sakta hai (roles). | `[Authorize(Roles = ...)]` |
| Do log aakhri item ek saath khareedein to? | Conditional UPDATE sirf tab stock kam karta hai jab kaafi ho; doosra order rollback hota hai. | `OrderService.PlaceOrderAsync` |
| Transaction kyun? | Stock, order aur cart ya sab save hon ya kuch bhi nahi. | `OrderService` |
| ViewModel kyun? | Form ki validation alag rahe aur user extra fields (over-posting) na bhej sake. | `ViewModels` |
| Dependency injection kahan hai? | Services `Program.cs` mein register, constructor se milti hain. | `Program.cs` |
| CSRF se bachao? | Har POST par anti-forgery token check hota hai. | `Program.cs` |
| Dockerfile ke do stages? | SDK wala build karta hai, chhoti runtime image sirf output chalati hai. | `Dockerfile` |
| Compose kya karta hai? | Web aur SQL Server dono containers, environment variables aur volumes ke saath. | `docker-compose.yml` |
| CI aur CD? | CI: har push par build aur test. CD: approval ke baad Azure deploy. | `.github/workflows/ci-cd.yml` |

## Khud try karein (instructor demo mein change karwa sakta hai)
1. Delivery fee Rs. 200 se 250 karein (`OrderService`).
2. Shop par "sirf in-stock products" ka filter lagayen (`ProductsController.Index`).
3. Product mein `Brand` field add karein: model, form, view aur nayi migration.
