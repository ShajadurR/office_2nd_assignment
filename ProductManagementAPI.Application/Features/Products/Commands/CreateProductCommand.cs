using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Products.Commands;

public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;

    public CreateProductCommand(string name, string description, decimal price, int stockQuantity, string categoryId, string sku)
    {
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        SKU = sku;
    }
}
