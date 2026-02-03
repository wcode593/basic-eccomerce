using dv_apicommerce.Models;
using dv_apicommerce.Models.Dtos;
using Mapster;

namespace dv_apicommerce.Mapping;

public static class UserMappingConfig
{
    public static void RegisterUserMappings(this TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>().TwoWays();
        config.NewConfig<User, CreateUserDto>().TwoWays();
        config.NewConfig<User, UserLoginDto>().TwoWays();
        config.NewConfig<User, UserLoginResponseDto>().TwoWays();
        config.NewConfig<ApplicationUser, UserDataDto>().TwoWays();
        config.NewConfig<ApplicationUser, UserDto>().TwoWays();
    }
}
