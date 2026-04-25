using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SO20262304.Domain.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SO20262304.Infrastructure.Interceptors;

public class AuditableEntityInterceptor : SaveChangesInterceptor
{
  public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
    DbContextEventData eventData,
    InterceptionResult<int> result,
    CancellationToken cancellationToken = default)
  {
    UpdateEntities(eventData.Context);
    return base.SavingChangesAsync(eventData, result, cancellationToken);
  }

  private void UpdateEntities(DbContext? context)
  {
    if (context == null) return;

    foreach (EntityEntry entry in context.ChangeTracker.Entries())
    {
      if (entry.State == EntityState.Added)
      {
        IProperty? createdAt = entry.Metadata.FindProperty("CreatedAt");
        if (createdAt != null)
        {
          entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
        }
      }

      if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
      {
        IProperty? updatedAt = entry.Metadata.FindProperty("UpdatedAt");
        if (updatedAt != null)
        {
          entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
        }
      }
    }
  }
}
