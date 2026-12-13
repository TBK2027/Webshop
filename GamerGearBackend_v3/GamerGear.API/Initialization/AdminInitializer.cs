using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Enums;
using GamerGear.Domain.Repositories;
namespace GamerGear.API.Initialization;
public static class AdminInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        if (await repository.CountAdminsAsync() > 0) return;
        var name = config["InitialAdmin:Username"];
        var email = config["InitialAdmin:Email"];
        var password = config["InitialAdmin:Password"];
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 256)
            throw new InvalidOperationException("Állítsd be az InitialAdmin adatokat a README szerint (12–256 karakteres jelszó).");
        if (await repository.GetByUsernameAsync(name.Trim()) is not null || await repository.GetByEmailAsync(email.Trim()) is not null)
            throw new InvalidOperationException("Az első admin neve vagy e-mail-címe már foglalt.");
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await repository.AddAsync(new User(name, email, hasher.Hash(password), UserRole.ADMIN));
    }
}
