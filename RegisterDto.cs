using System.ComponentModel.DataAnnotations;
namespace GamerGear.Application.DTOs.Auth;
public class RegisterDto
{
    [Required, StringLength(50)] public string Username { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(256, MinimumLength = 12)] public string Password { get; set; } = string.Empty;
}
