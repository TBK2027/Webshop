using GamerGear.Application.DTOs.Auth;
using GamerGear.Application.DTOs.User;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Exceptions;
using GamerGear.Domain.Enums;
using GamerGear.Domain.Repositories;
namespace GamerGear.Application.Services;

public class AuthService(IUserRepository repository, IPasswordHasher hasher, IJwtTokenGenerator tokenGenerator) : IAuthService
{
    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 12 || dto.Password.Length > 256)
            throw new ArgumentException("A jelszó 12–256 karakter legyen.");
        if (await repository.GetByUsernameAsync(dto.Username.Trim()) is not null ||
            await repository.GetByEmailAsync(dto.Email.Trim()) is not null)
            throw new ConflictException("A felhasználónév vagy e-mail-cím már foglalt.");
        var user = new User(dto.Username, dto.Email, hasher.Hash(dto.Password), UserRole.GUEST);
        await repository.AddAsync(user);
        return new UserDto(user.Id, user.Username, user.Email, user.Role, user.CreatedAt);
    }
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await repository.GetByUsernameAsync(dto.Username.Trim());
        if (user is null || !hasher.Verify(user.PasswordHash, dto.Password)) return null;
        return tokenGenerator.Generate(user);
    }
}
