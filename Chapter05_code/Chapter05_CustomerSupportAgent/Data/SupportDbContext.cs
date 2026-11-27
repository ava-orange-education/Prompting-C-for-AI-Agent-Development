using Microsoft.EntityFrameworkCore;

namespace CustomerSupportAgent.Data;

// A single order the support agent can look up and, when eligible, refund.
public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; } = string.Empty;
    // Status drives the refund rule: only "Delivered" orders may be refunded.
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

// A minimal Entity Framework Core context. It uses the in-memory provider so the
// sample runs with no external database server; in production this would point at
// SQLite, SQL Server, or PostgreSQL by changing only the provider line below.
public class SupportDbContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseInMemoryDatabase("support");

    // Creates the database on first run and seeds a few orders in mixed states
    // so the reader can exercise both the "delivered" and "not yet" refund paths.
    public void EnsureSeeded()
    {
        Database.EnsureCreated();
        if (Orders.Any())
        {
            return;
        }

        Orders.AddRange(
            new Order { Id = 1001, Customer = "Ada Lovelace", Status = "In Transit", Total = 49.90m },
            new Order { Id = 1002, Customer = "Alan Turing", Status = "Delivered", Total = 129.00m },
            new Order { Id = 1003, Customer = "Grace Hopper", Status = "Delivered", Total = 15.50m });
        SaveChanges();
    }
}
