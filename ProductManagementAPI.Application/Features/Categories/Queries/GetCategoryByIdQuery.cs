using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Categories.Queries;

public class GetCategoryByIdQuery : IRequest<CategoryDto>
{
    public string Id { get; set; } = string.Empty;

    public GetCategoryByIdQuery(string id)
    {
        Id = id;
    }
}
