using GamerGear.Application.DTOs.User;
using GamerGear.Domain.Enums;
namespace GamerGear.Application.Interfaces;
public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?> ChangeRoleAsync(int id, UserRole role);
    Task<bool> DeleteAsync(int id, int currentUserId);
}
