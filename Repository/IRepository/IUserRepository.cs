using System;
using dv_apicommerce.Models;
using dv_apicommerce.Models.Dtos;

namespace dv_apicommerce.Repository;

public interface IUserRepository
{

    ICollection<ApplicationUser> GetUsers();
    ApplicationUser? GetUser(string id);
    bool IsUniqueUser(string username);
    Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto);
    Task<UserDataDto> Register(CreateUserDto createUserDto);
}
