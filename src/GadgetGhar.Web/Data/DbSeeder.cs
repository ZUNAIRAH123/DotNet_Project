using GadgetGhar.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Web.Data;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

public static class DbSeeder
{
    /// <summary>Applies migrations (when enabled) and inserts roles, the admin account and sample products.</summary>
    public static async Task InitialiseAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var config = app.Configuration;
        var logger = services.GetRequiredService<ILogger<ApplicationDbContext>>();
        var db = services.GetRequiredService<ApplicationDbContext>();

        if (config.GetValue<bool>("Database:MigrateOnStartup"))
        {
            if (!db.Database.GetMigrations().Any())
                throw new InvalidOperationException(
                    "No EF Core migrations found. Run: dotnet ef migrations add InitialCreate --project src/GadgetGhar.Web -o Data/Migrations");

            // SQL Server in Docker can take a while to accept connections.
            for (var attempt = 1; ; attempt++)
            {
                try { await db.Database.MigrateAsync(); break; }
                catch (Exception ex) when (attempt < 10)
                {
                    logger.LogWarning(ex, "Database not ready (attempt {Attempt}).", attempt);
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            }
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Admin, Roles.Customer })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await SeedAdminAsync(services, config, logger);
        await SeedCatalogueAsync(db);
    }

    private static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:AdminEmail / Seed:AdminPassword not set; no admin account was created.");
            return;
        }

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        if (await users.FindByEmailAsync(email) is not null) return;

        var admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(admin, password);
        if (result.Succeeded)
            await users.AddToRoleAsync(admin, Roles.Admin);
        else
            logger.LogError("Admin not created: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
    }

    private static async Task SeedCatalogueAsync(ApplicationDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        Product P(string name, string description, decimal price, int stock, string image) => new()
        {
            Name = name, Description = description, Price = price, Stock = stock,
            ImagePath = $"/images/products/{image}.svg"
        };

        db.Categories.AddRange(
            new Category
            {
                Name = "Audio", Description = "Earbuds, headphones and speakers",
                Products =
                {
                    P("AirBeat Wireless Earbuds", "Bluetooth 5.3 earbuds with charging case and 24 hour total battery.", 3499, 40, "earbuds"),
                    P("BassLine Headphones", "Over-ear wireless headphones with soft cushions and built-in mic.", 5999, 15, "headphones"),
                    P("PocketBoom Speaker", "Splash resistant portable speaker with 10 hour playback.", 2899, 25, "speaker")
                }
            },
            new Category
            {
                Name = "Charging", Description = "Chargers, cables and power banks",
                Products =
                {
                    P("VoltMax 20000mAh Power Bank", "Fast charging power bank with two USB outputs and Type-C input.", 4999, 30, "powerbank"),
                    P("33W Fast Charger", "Compact wall charger with over-heat and short-circuit protection.", 1799, 60, "charger"),
                    P("Braided Type-C Cable", "1.5 metre braided cable rated for 3A charging.", 599, 100, "cable")
                }
            },
            new Category
            {
                Name = "Protection", Description = "Cases and screen protectors",
                Products =
                {
                    P("ShockGuard Phone Case", "Slim transparent case with raised corners.", 899, 50, "case"),
                    P("Tempered Glass Protector", "9H hardness screen protector with alignment kit.", 499, 0, "glass")
                }
            });

        await db.SaveChangesAsync();
    }
}
