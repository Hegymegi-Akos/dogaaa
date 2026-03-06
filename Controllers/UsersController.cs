using Microsoft.AspNetCore.Mvc;
using Könyvkölcsönzõ.Models;
using Könyvkölcsönzõ.Services;

namespace Könyvkölcsönzõ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existingUser = await _userService.GetByUsernameAsync(request.Username);
            if (existingUser != null)
                return BadRequest("A felhasználónév már foglalt.");

            var user = await _userService.RegisterAsync(
                request.Username, request.Email, request.Password, request.Role);

            return Ok(new { user.Id, user.Username, user.Email, user.Role });
        }
    }
}
