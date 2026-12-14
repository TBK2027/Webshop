using System.ComponentModel.DataAnnotations;
namespace GamerGear.Application.DTOs.Auth;
public class LoginDto
{
    [Required, StringLength(50)] public string Username { get; set; } = string.Empty;
    [Required, StringLength(256)] public string Password { get; set; } = string.Empty;
}
