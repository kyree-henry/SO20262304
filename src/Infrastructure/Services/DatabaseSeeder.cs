using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SO20262304.Application.Services;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Enums;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Infrastructure.Services;

public class DatabaseSeeder(
  ApplicationDbContext db,
  IConfiguration configuration,
  ILogger<DatabaseSeeder> logger) : IDatabaseSeeder
{
  public async Task Initialize()
  {
    int productCount = configuration.GetValue<int>("SeedSettings:ProductCount", 40);
    int orderCount = configuration.GetValue<int>("SeedSettings:OrderCount", 10);

    if (await db.Products.AnyAsync())
    {
      logger.LogInformation("Database already has products. Skipping product seeding.");
    }
    else
    {
      logger.LogInformation("Seeding {Count} products...", productCount);
      List<Product> products = [];
      for (int i = 1; i <= productCount; i++)
      {
        products.Add(new Product
        {
          Sku = $"SKU-{i:D4}",
          Name = $"Product {i}",
          StockQuantity = Random.Shared.Next(50, 500),
          ReorderLevel = Random.Shared.Next(10, 50),
          Price = (decimal)(Random.Shared.NextDouble() * 500 + 10)
        });
      }
      db.Products.AddRange(products);
      await db.SaveChangesAsync();
      logger.LogInformation("Product seeding completed.");
    }

    if (await db.Orders.AnyAsync())
    {
      logger.LogInformation("Database already has orders. Skipping order seeding.");
    }
    else
    {
      logger.LogInformation("Seeding {Count} orders...", orderCount);
      List<Product> availableProducts = await db.Products.ToListAsync();
      List<Order> orders = [];

      for (int i = 1; i <= orderCount; i++)
      {
        Order order = new()
        {
          OrderNumber = $"ORD-SEED-{DateTime.UtcNow:yyyyMMdd}-{i:D4}",
          Status = OrderStatus.Paid,
          TotalPrice = 0
        };

        int itemCount = Random.Shared.Next(1, 6);
        for (int j = 0; j < itemCount; j++)
        {
          Product product = availableProducts[Random.Shared.Next(availableProducts.Count)];
          int qty = Random.Shared.Next(1, 5);
          
          order.Items.Add(new OrderItem
          {
            ProductId = product.Id,
            Quantity = qty,
            UnitPrice = product.Price,
            ProductSku = product.Sku,
            ProductName = product.Name
          });
          
          order.TotalPrice += product.Price * qty;
        }

        orders.Add(order);
      }

      db.Orders.AddRange(orders);
      await db.SaveChangesAsync();
      logger.LogInformation("Order seeding completed.");
    }
  }
}
