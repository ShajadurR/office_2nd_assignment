using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Categories.Queries;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    private readonly IRepository<Category> _repository;
    private readonly ICacheService _cacheService;

    public GetCategoryByIdQueryHandler(IRepository<Category> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"category:{request.Id}";

        var cachedData = await _cacheService.GetAsync<CategoryDto>(cacheKey);
        if (cachedData != null)
            return cachedData;

        var category = await _repository.GetByIdAsync(request.Id);
        if (category == null)
            throw new KeyNotFoundException($"Category with ID {request.Id} not found");

        var categoryDto = category.Adapt<CategoryDto>();
        await _cacheService.SetAsync(cacheKey, categoryDto, TimeSpan.FromMinutes(10));

        return categoryDto;
    }
}
