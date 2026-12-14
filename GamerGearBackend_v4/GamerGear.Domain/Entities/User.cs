using System.ComponentModel.DataAnnotations;
using GamerGear.Domain.Enums;
namespace GamerGear.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { } // EF Core
    public User(string username, string email, string passwordHash, UserRole role = UserRole.GUEST)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 50)
            throw new ArgumentException("Érvénytelen felhasználónév.");
        if (string.IsNullOrWhiteSpace(email) || email.Trim().Length > 254 || !new EmailAddressAttribute().IsValid(email.Trim()))
            throw new ArgumentException("Érvénytelen e-mail-cím.");
        if (string.IsNullOrWhiteSpace(passwordHash) || passwordHash.Length > 512)
            throw new ArgumentException("Érvénytelen jelszóhash.");
        Username = username.Trim(); Email = email.Trim(); PasswordHash = passwordHash;
        ChangeRole(role);
        CreatedAt = DateTime.UtcNow;
    }
    public void ChangeRole(UserRole role)
    {
        if (!Enum.IsDefined(role)) throw new ArgumentException("Érvénytelen szerepkör.");
        Role = role;
    }
}
