# One-time setup on Windows: restores packages, stores the admin login as a user secret,
# creates the first EF Core migration and builds the database objects.
$ErrorActionPreference = "Stop"
function Run { param([scriptblock]$cmd) & $cmd; if ($LASTEXITCODE -ne 0) { throw "Command failed: $cmd" } }

Set-Location $PSScriptRoot
$web = "src/GadgetGhar.Web"

Run { dotnet restore GadgetGhar.sln }
Run { dotnet tool restore }

$email = Read-Host "Admin email (e.g. admin@gadgetghar.local)"
$password = Read-Host "Admin password (8+ chars: upper, lower, number, symbol)"
Run { dotnet user-secrets set "Seed:AdminEmail" $email --project $web }
Run { dotnet user-secrets set "Seed:AdminPassword" $password --project $web }

$env:ASPNETCORE_ENVIRONMENT = "Development"
if (-not (Test-Path "$web/Data/Migrations")) {
    Run { dotnet ef migrations add InitialCreate --project $web -o Data/Migrations }
}
Run { dotnet ef database update --project $web }
Run { dotnet test GadgetGhar.sln }

Write-Host "`nSetup complete. Start the site with:  dotnet run --project $web" -ForegroundColor Green
