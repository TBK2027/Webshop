namespace GamerGear.Application.DTOs.Auth;
public record AuthResponseDto(string Token, DateTime ExpiresAt, string Username, string Role);
