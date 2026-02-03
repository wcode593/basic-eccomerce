using dv_apicommerce.Models.Dtos;
using Mapster;

namespace dv_apicommerce.Mapping;

public static class CategoryMappingConfig
{
    public static void RegisterCategoryMappings(this TypeAdapterConfig config)
    {
        config.NewConfig<Category, CategoryDto>().TwoWays();
        config.NewConfig<Category, CreateCategoryDto>().TwoWays();
    }
}
