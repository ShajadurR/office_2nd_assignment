using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Categories.Queries;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryDto>>
{
    private readonly IRepository<Category> _repository;
    private readonly ICacheService _cacheService;

    public GetAllCategoriesQueryHandler(IRepository<Category> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        const string cacheKey = "categories:all";

        var cachedData = await _cacheService.GetAsync<IEnumerable<CategoryDto>>(cacheKey);
        if (cachedData != null)
            return cachedData;

        var categories = await _repository.GetAllAsync();
        var categoryDtos = categories.Adapt<IEnumerable<CategoryDto>>();

        await _cacheService.SetAsync(cacheKey, categoryDtos, TimeSpan.FromMinutes(10));

        return categoryDtos;
    }
}
