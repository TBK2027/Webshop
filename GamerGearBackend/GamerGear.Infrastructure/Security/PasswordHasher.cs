using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using Microsoft.AspNetCore.Identity;
namespace GamerGear.Infrastructure.Security;
public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();
    // Az Identity alapértelmezett hash algoritmusa nem használja a user objektumot.
    public string Hash(string password) => _hasher.HashPassword(null!, password);
    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}
