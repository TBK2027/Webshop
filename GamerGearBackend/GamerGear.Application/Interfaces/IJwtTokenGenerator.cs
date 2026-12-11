using GamerGear.Application.DTOs.Auth;
using GamerGear.Domain.Entities;
namespace GamerGear.Application.Interfaces;
public interface IJwtTokenGenerator
{
    AuthResponseDto Generate(User user);
}
