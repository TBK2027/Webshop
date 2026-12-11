using GamerGear.Application.DTOs.User;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Enums;
using GamerGear.Domain.Exceptions;
using GamerGear.Domain.Repositories;
namespace GamerGear.Application.Services;

public class UserService(IUserRepository repository) : IUserService
{
    // Egy API-példányon belül sorosítjuk az adminmódosításokat.
    private static readonly SemaphoreSlim AdminLock = new(1, 1);
    private static UserDto Map(User u) => new(u.Id, u.Username, u.Email, u.Role, u.CreatedAt);
    public async Task<List<UserDto>> GetAllAsync() => (await repository.GetAllAsync()).Select(Map).ToList();
    public async Task<UserDto?> GetByIdAsync(int id) => await repository.GetByIdAsync(id) is { } u ? Map(u) : null;
    public async Task<UserDto?> ChangeRoleAsync(int id, UserRole role)
    {
        await AdminLock.WaitAsync();
        try
        {
            var user = await repository.GetByIdAsync(id);
            if (user is null) return null;
            if (user.Role == UserRole.ADMIN && role != UserRole.ADMIN && await repository.CountAdminsAsync() <= 1)
                throw new ConflictException("Az utolsó admin nem fokozható le.");
            user.ChangeRole(role);
            await repository.UpdateAsync(user);
            return Map(user);
        }
        finally { AdminLock.Release(); }
    }
    public async Task<bool> DeleteAsync(int id, int currentUserId)
    {
        await AdminLock.WaitAsync();
        try
        {
            var user = await repository.GetByIdAsync(id);
            if (user is null) return false;
            if (id == currentUserId) throw new ConflictException("A saját fiók nem törölhető.");
            if (user.Role == UserRole.ADMIN && await repository.CountAdminsAsync() <= 1)
                throw new ConflictException("Az utolsó admin nem törölhető.");
            await repository.DeleteAsync(user);
            return true;
        }
        finally { AdminLock.Release(); }
    }
}
