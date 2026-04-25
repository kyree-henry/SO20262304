using FluentValidation;
using SO20262304.Application.Mapping;
using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;
using SO20262304.Infrastructure.Persistence;

namespace SO20262304.Api.Features.Products.CreateProduct;

public record CreateProductRequest(
  string Sku,
  string Name,
  int StockQuantity,
  int ReorderLevel,
  decimal Price);

public record CreateProductCommand(CreateProductRequest Request);

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
  public CreateProductCommandValidator()
  {
    RuleFor(x => x.Request).NotNull();
    RuleFor(x => x.Request.Sku).NotEmpty().MaximumLength(50);
    RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    RuleFor(x => x.Request.StockQuantity).GreaterThanOrEqualTo(0);
    RuleFor(x => x.Request.ReorderLevel).GreaterThanOrEqualTo(0);
  }
}

public static class CreateProductCommandHandler
{
  public static async Task<ProductModel> Handle(
    CreateProductCommand command,
    ApplicationDbContext db,
    CancellationToken ct)
  {
    Product entity = new()
    {
      Sku = command.Request.Sku,
      Name = command.Request.Name,
      StockQuantity = command.Request.StockQuantity,
      ReorderLevel = command.Request.ReorderLevel,
      Price = command.Request.Price
    };
    
    db.Products.Add(entity);
    await db.SaveChangesAsync(ct);
    
    return entity.ToModel();
  }
}