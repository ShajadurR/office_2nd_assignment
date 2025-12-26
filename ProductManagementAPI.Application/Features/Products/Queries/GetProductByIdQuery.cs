using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductDto>
{
    public string Id { get; set; } = string.Empty;

    public GetProductByIdQuery(string id)
    {
        Id = id;
    }
}
