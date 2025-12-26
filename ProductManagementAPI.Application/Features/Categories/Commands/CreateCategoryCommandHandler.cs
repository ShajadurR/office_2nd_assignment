using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Categories.Commands;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly IRepository<Category> _repository;
    private readonly ICacheService _cacheService;

    public CreateCategoryCommandHandler(IRepository<Category> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description
        };

        var createdCategory = await _repository.CreateAsync(category);
        
        // Invalidate cache
        await _cacheService.RemoveAsync("categories:all");

        return createdCategory.Adapt<CategoryDto>();
    }
}
