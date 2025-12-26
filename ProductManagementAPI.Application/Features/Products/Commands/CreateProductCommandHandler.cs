using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Products.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IRepository<Product> _repository;
    private readonly ICacheService _cacheService;

    public CreateProductCommandHandler(IRepository<Product> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId,
            SKU = request.SKU
        };

        var createdProduct = await _repository.CreateAsync(product);

        // Invalidate cache
        await _cacheService.RemoveAsync("products:all");

        return createdProduct.Adapt<ProductDto>();
    }
}
