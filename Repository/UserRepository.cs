using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using dv_apicommerce.Data;
using dv_apicommerce.Models;
using dv_apicommerce.Models.Dtos;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace dv_apicommerce.Repository;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _db;
    private readonly string? secretKey;


    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IMapper _mapper;

    public UserRepository(
        ApplicationDbContext db,
        IConfiguration configuration,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IMapper mapper
    )
    {
        _db = db;
        secretKey = configuration.GetValue<string>("ApiSettings:SecretKey");
        _userManager = userManager;
        _roleManager = roleManager;
        _mapper = mapper;
    }

    public ApplicationUser? GetUser(string id) => _db.ApplicationUsers.FirstOrDefault(u => u.Id == id);

    public ICollection<ApplicationUser> GetUsers() => _db.ApplicationUsers.OrderBy(u => u.UserName).ToList();

    public bool IsUniqueUser(string username) => !_db.Users.Any(u => u.UserName.ToLower().Trim() == username.ToLower().Trim());

    public async Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto)
    {
        if (string.IsNullOrEmpty(userLoginDto.Username)) return new UserLoginResponseDto() { User = null, Token = "", Message = "Username is required" };
        var user = _db.ApplicationUsers.FirstOrDefault<ApplicationUser>(
          u => u.UserName != null && u.UserName.ToLower().Trim() == userLoginDto.Username.ToLower().Trim()
        );
        if (user is null) return new UserLoginResponseDto() { User = null, Token = "", Message = "Username not found" };
        if (userLoginDto.Password is null) return new UserLoginResponseDto() { User = null, Token = "", Message = "Password is required" };
        bool isValid = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);
        if (!isValid) return new UserLoginResponseDto() { User = null, Token = "", Message = "Invalid Password" };

        // ! JWT
        var handlerToken = new JwtSecurityTokenHandler();
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException("Secret key isn't configured");
        }
        var roles = await _userManager.GetRolesAsync(user);
        var key = Encoding.UTF8.GetBytes(secretKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim("username", user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? string.Empty)
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = handlerToken.CreateToken(tokenDescriptor);
        return new UserLoginResponseDto()
        {
            Token = handlerToken.WriteToken(token),
            User = _mapper.From(user).AdaptToType<UserDataDto>(),
            Message = "User logged successfully"
        };
    }

    public async Task<UserDataDto> Register(CreateUserDto createUserDto)
    {
        if (string.IsNullOrEmpty(createUserDto.Username)) throw new ArgumentNullException("Username is required");
        if (createUserDto.Password is null) throw new ArgumentNullException("Password is required");
        var user = new ApplicationUser()
        {
            UserName = createUserDto.Username,
            Email = createUserDto.Username,
            NormalizedEmail = createUserDto.Username.ToUpper(),
            Name = createUserDto.Name
        };
        var result = await _userManager.CreateAsync(user, createUserDto.Password);
        if (result.Succeeded)
        {
            var userRole = createUserDto.Role ?? "User";
            var roleExists = await _roleManager.RoleExistsAsync(userRole);
            if (!roleExists)
            {
                var identityRole = new IdentityRole(userRole);
                await _roleManager.CreateAsync(identityRole);
            }
            await _userManager.AddToRoleAsync(user, userRole);
            var createdUser = _db.ApplicationUsers.FirstOrDefault(u => u.UserName == createUserDto.Username);
            return _mapper.From(createdUser).AdaptToType<UserDataDto>();
        }
        var errs = string.Join(",", result.Errors);
        throw new ApplicationException($"Register creation failed: {errs}");
    }
}
