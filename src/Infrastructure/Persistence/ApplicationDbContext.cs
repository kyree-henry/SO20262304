using Microsoft.EntityFrameworkCore;
using SO20262304.Domain.Entities;
using System.Reflection;
using SO20262304.Infrastructure.Configurations;

namespace SO20262304.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

  public DbSet<Product> Products => Set<Product>();
  public DbSet<Order> Orders => Set<Order>();
  public DbSet<OrderItem> OrderItems => Set<OrderItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    IEnumerable<IEntityFrameWorkMapping> mappings = Assembly.GetExecutingAssembly()
      .GetTypes()
      .Where(t => typeof(IEntityFrameWorkMapping).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
      .Select(Activator.CreateInstance)
      .Cast<IEntityFrameWorkMapping>();

    foreach (IEntityFrameWorkMapping mapping in mappings)
    {
      mapping.Map(modelBuilder);
    }

    base.OnModelCreating(modelBuilder);
  }
}
