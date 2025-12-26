using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Products.Queries;

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
