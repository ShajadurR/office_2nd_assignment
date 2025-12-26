using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Products.Queries;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IRepository<Product> _repository;
    private readonly ICacheService _cacheService;

    public GetAllProductsQueryHandler(IRepository<Product> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        const string cacheKey = "products:all";

        var cachedData = await _cacheService.GetAsync<IEnumerable<ProductDto>>(cacheKey);
        if (cachedData != null)
            return cachedData;

        var products = await _repository.GetAllAsync();
        var productDtos = products.Adapt<IEnumerable<ProductDto>>();

        await _cacheService.SetAsync(cacheKey, productDtos, TimeSpan.FromMinutes(10));

        return productDtos;
    }
}
