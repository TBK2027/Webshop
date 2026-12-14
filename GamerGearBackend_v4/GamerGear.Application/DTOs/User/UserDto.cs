using GamerGear.Domain.Enums;
namespace GamerGear.Application.DTOs.User;
public record UserDto(int Id, string Username, string Email, UserRole Role, DateTime CreatedAt);
