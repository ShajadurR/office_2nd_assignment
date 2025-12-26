using MediatR;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Categories.Commands;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly IRepository<Category> _repository;
    private readonly ICacheService _cacheService;

    public DeleteCategoryCommandHandler(IRepository<Category> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id);
        if (!exists)
            throw new KeyNotFoundException($"Category with ID {request.Id} not found");

        var result = await _repository.DeleteAsync(request.Id);

        // Invalidate cache
        await _cacheService.RemoveAsync("categories:all");
        await _cacheService.RemoveAsync($"category:{request.Id}");

        return result;
    }
}
