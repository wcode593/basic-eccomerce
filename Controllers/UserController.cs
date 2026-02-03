using Asp.Versioning;
using dv_apicommerce.Messages;
using dv_apicommerce.Models.Dtos;
using dv_apicommerce.Repository;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dv_apicommerce.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersionNeutral]
    public class UserController : ControllerBase
    {
        // * Configs
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        // * Constructor
        public UserController(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            var users = _userRepository.GetUsers();
            var usersDto = _mapper.From(users).AdaptToType<List<UserDto>>();
            return Ok(usersDto);
        }

        [HttpGet("{userId}", Name = "GetUser")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUser(string userId)
        {
            var user = _userRepository.GetUser(userId);
            if (user == null) return NotFound($"El usuario con el id {userId} no existe.");
            var userDto = _mapper.From(user).AdaptToType<UserDto>();
            return Ok(userDto);
        }

        [AllowAnonymous]
        [HttpPost("RegisterUser")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto createUserDto)
        {
            if (createUserDto == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrWhiteSpace(createUserDto.Username)) return BadRequest("Username is required.");
            if (!_userRepository.IsUniqueUser(createUserDto.Username)) return BadRequest("Username already exists.");
            var result = await _userRepository.Register(createUserDto);
            if (result == null) return StatusCode(StatusCodes.Status500InternalServerError, "User creation failed.");
            return CreatedAtRoute("GetUser", new { userId = result.Id }, result);
        }

        [AllowAnonymous]
        [HttpPost("LoginUser")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginUser([FromBody] UserLoginDto userLoginDto)
        {
            if (userLoginDto == null || !ModelState.IsValid) return BadRequest(ModelState);
            var user = await _userRepository.Login(userLoginDto);
            if (user == null) return Unauthorized();
            return Ok(user);
        }
    }
}
