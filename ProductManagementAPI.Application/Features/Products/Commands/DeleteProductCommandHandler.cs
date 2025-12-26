using MediatR;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;

namespace ProductManagementAPI.Application.Features.Products.Commands;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly ICacheService _cacheService;

    public DeleteProductCommandHandler(IRepository<Product> repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id);
        if (!exists)
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");

        var result = await _repository.DeleteAsync(request.Id);

        // Invalidate cache
        await _cacheService.RemoveAsync("products:all");
        await _cacheService.RemoveAsync($"product:{request.Id}");

        return result;
    }
}
