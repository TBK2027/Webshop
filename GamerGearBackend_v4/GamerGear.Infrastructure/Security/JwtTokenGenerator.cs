using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GamerGear.Application.DTOs.Auth;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
namespace GamerGear.Infrastructure.Security;
public class JwtTokenGenerator(string issuer, string audience, SymmetricSecurityKey key, int expiryMinutes) : IJwtTokenGenerator
{
    public AuthResponseDto Generate(User user)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(expiryMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("name", user.Username),
            new Claim("role", user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(issuer, audience, claims, now, expires,
            new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Username, user.Role.ToString());
    }
}
