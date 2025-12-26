using MediatR;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Features.Categories.Commands;

public class UpdateCategoryCommand : IRequest<CategoryDto>
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public UpdateCategoryCommand(string id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
}
