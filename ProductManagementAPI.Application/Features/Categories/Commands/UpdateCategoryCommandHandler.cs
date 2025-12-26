using Mapster;
using MediatR;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Categories.Commands;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly IRepository<Category> _repository;
    private readonly ICacheService _cacheService;

    public UpdateCategoryCommandHandler(IRepository<Category> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(request.Id);
        if (category == null)
            throw new KeyNotFoundException($"Category with ID {request.Id} not found");

        category.Name = request.Name;
        category.Description = request.Description;

        var updatedCategory = await _repository.UpdateAsync(category);

        // Invalidate cache
        await _cacheService.RemoveAsync("categories:all");
        await _cacheService.RemoveAsync($"category:{request.Id}");

        return updatedCategory.Adapt<CategoryDto>();
    }
}
