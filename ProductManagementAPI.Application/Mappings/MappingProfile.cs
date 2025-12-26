using Mapster;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Core.Entities;

namespace ProductManagementAPI.Application.Mappings;

public class MappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Category mappings
        config.NewConfig<Category, CategoryDto>();
        config.NewConfig<CreateCategoryDto, Category>();
        config.NewConfig<UpdateCategoryDto, Category>();

        // Product mappings
        config.NewConfig<Product, ProductDto>();
        config.NewConfig<CreateProductDto, Product>();
        config.NewConfig<UpdateProductDto, Product>();

        // User mappings
        config.NewConfig<User, LoginResponse>();
    }
}
