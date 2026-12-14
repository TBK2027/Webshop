using GamerGear.Application.DTOs.Auth;
using GamerGear.Application.DTOs.User;
namespace GamerGear.Application.Interfaces;
public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}
