using GadgetGhar.Web.Data;
using GadgetGhar.Web.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GadgetGhar.Tests;

/// <summary>A fresh relational database in memory for each test, with one customer, address and product.</summary>
public sealed class TestDatabase : IDisposable
{
    public const string UserId = "customer-1";
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    public ApplicationDbContext Db { get; }
    public Product Product { get; }
    public Address Address { get; }

    public TestDatabase(int stock = 5, decimal price = 1000m)
    {
        _connection.Open();
        Db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        Db.Database.EnsureCreated();

        Db.Users.Add(new ApplicationUser { Id = UserId, UserName = "c@test.pk", Email = "c@test.pk" });
        Address = new Address { UserId = UserId, RecipientName = "Ali", Phone = "03001234567", Street = "1 Mall Road", City = "Lahore", Province = "Punjab" };
        Product = new Product { Name = "Cable", Description = "Test", Price = price, Stock = stock, Category = new Category { Name = "Charging" } };
        Db.AddRange(Address, Product);
        Db.SaveChanges();
    }

    /// <summary>Reads stock straight from the database, ignoring tracked objects.</summary>
    public int CurrentStock() => Db.Products.AsNoTracking().Single(p => p.Id == Product.Id).Stock;

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
