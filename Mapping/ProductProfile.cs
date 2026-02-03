using dv_apicommerce.Models.Dtos;
using Mapster;

namespace dv_apicommerce.Mapping.Products;

public static class ProductMappingConfig
{
    public static void RegisterProductMappings(this TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>()
            .Map(dest => dest.CategoryName, src => src.Category.Name)
            .TwoWays();
        config.NewConfig<Product, CreateProductDto>().TwoWays();
        config.NewConfig<Product, UpdateProductDto>().TwoWays();
    }
}
