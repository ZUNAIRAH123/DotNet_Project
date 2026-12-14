# GadgetGhar

Online mobile accessories store built with ASP.NET Core MVC 10, Entity Framework Core (Code-First), SQL Server, Bootstrap, Docker, GitHub Actions and Microsoft Azure. Payment is Cash on Delivery; no card data is collected.

## Features
- Registration, login, lockout, Admin and Customer roles (ASP.NET Core Identity)
- Profile, password change, multiple delivery addresses
- Products and categories with image upload, search, filter, price sorting, paging
- Database cart, checkout, order numbers, order history, status tracking
- Stock reduced on order and restored on cancellation
- Reviews by verified buyers, admin moderation
- Admin dashboard, customer management, sales, product and status reports

## Requirements
- .NET 10 SDK
- SQL Server LocalDB or Express, or Docker Desktop
- Visual Studio 2026 (18.x) or VS Code (optional)
- Git

## Run locally (Windows)
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1
dotnet run --project src/GadgetGhar.Web
```
Open http://localhost:5080. The setup script creates the first EF Core migration in `src/GadgetGhar.Web/Data/Migrations`. **Commit that folder.**

For SQL Server Express instead of LocalDB:
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=GadgetGharDb;Trusted_Connection=True;TrustServerCertificate=True" --project src/GadgetGhar.Web
```
Run that before `setup.ps1`.

## Run with Docker
Run `setup.ps1` (or add the migration) first, then:
```powershell
copy .env.example .env     # fill in DB_PASSWORD and ADMIN_PASSWORD
docker compose up --build
```
Open http://localhost:8080. Stop with `docker compose down` (`-v` also deletes the data).

## Database changes
```powershell
dotnet ef migrations add <Name> --project src/GadgetGhar.Web -o Data/Migrations
dotnet ef database update --project src/GadgetGhar.Web
```

## Tests
```powershell
dotnet test
```
Tests use SQLite in memory, so SQL Server is not needed for them.

## Documentation
- [Project report](docs/PROJECT-REPORT.md)
- [ER diagram](docs/er-diagram.png)
- [Azure deployment and CI/CD](docs/DEPLOYMENT.md)
- [Testing report](docs/TESTING-REPORT.md)
