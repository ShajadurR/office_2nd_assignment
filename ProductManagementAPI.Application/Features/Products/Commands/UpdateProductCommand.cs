using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Products.Commands;

public class UpdateProductCommand : IRequest<ProductDto>
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;

    public UpdateProductCommand(string id, string name, string description, decimal price, int stockQuantity, string categoryId, string sku)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        SKU = sku;
    }
}
