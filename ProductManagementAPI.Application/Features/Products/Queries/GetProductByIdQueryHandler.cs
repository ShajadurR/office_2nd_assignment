using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Products.Queries;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IRepository<Product> _repository;
    private readonly ICacheService _cacheService;

    public GetProductByIdQueryHandler(IRepository<Product> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"product:{request.Id}";

        var cachedData = await _cacheService.GetAsync<ProductDto>(cacheKey);
        if (cachedData != null)
            return cachedData;

        var product = await _repository.GetByIdAsync(request.Id);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");

        var productDto = product.Adapt<ProductDto>();
        await _cacheService.SetAsync(cacheKey, productDto, TimeSpan.FromMinutes(10));

        return productDto;
    }
}
