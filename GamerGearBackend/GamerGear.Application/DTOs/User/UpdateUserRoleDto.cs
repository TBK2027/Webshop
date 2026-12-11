using System.ComponentModel.DataAnnotations;
using GamerGear.Domain.Enums;
namespace GamerGear.Application.DTOs.User;
public class UpdateUserRoleDto
{
    [Required, EnumDataType(typeof(UserRole))] public UserRole? Role { get; set; }
}
