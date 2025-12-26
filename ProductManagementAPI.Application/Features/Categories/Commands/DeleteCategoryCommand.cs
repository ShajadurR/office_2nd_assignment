using MediatR;

namespace ProductManagementAPI.Application.Features.Categories.Commands;

public class DeleteCategoryCommand : IRequest<bool>
{
    public string Id { get; set; } = string.Empty;

    public DeleteCategoryCommand(string id)
    {
        Id = id;
    }
}
