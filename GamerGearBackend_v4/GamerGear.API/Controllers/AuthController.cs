using GamerGear.Application.DTOs.Auth;
using GamerGear.Application.DTOs.User;
using GamerGear.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GamerGear.API.Controllers;
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto input)
    {
        var user = await service.RegisterAsync(input);
        return StatusCode(StatusCodes.Status201Created, user);
    }
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto input)
    {
        var result = await service.LoginAsync(input);
        return result is null ? Unauthorized(new { message = "Hibás felhasználónév vagy jelszó." }) : Ok(result);
    }
}
