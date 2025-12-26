using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Categories.Queries;

public class GetAllCategoriesQuery : IRequest<IEnumerable<CategoryDto>>
{
}
